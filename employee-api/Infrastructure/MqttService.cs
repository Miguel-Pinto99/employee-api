using System.Collections.Concurrent;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Exceptions;

namespace employee_api.Infrastructure
{
    /// <summary>
    /// Publishes retained messages and keeps the broker connection alive in the background.
    /// </summary>
    public class MqttService : BackgroundService, IMqttService
    {
        private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

        private readonly ILogger<MqttService> _logger;
        private readonly string _host;
        private readonly int _port;
        private readonly TimeSpan _retryDelay;
        private readonly IMqttClient _client = new MqttFactory().CreateMqttClient();
        private readonly SemaphoreSlim _clientLock = new(1, 1);

        // Every message is retained, so only the latest payload of each topic has to survive an outage.
        private readonly ConcurrentDictionary<string, string?> _latestPayloads = new();
        private bool _outageLogged;

        public MqttService(IConfiguration configuration, ILogger<MqttService> logger)
        {
            _logger = logger;
            _host = configuration.GetValue("Mqtt:Host", "localhost")!;
            _port = configuration.GetValue("Mqtt:Port", 1883);
            _retryDelay = TimeSpan.FromSeconds(configuration.GetValue("Mqtt:RetrySeconds", 5.0));
        }

        public async Task PublishOnTopicAsync(string? payLoad, string topic, CancellationToken cancellationToken)
        {
            await _clientLock.WaitAsync(cancellationToken);
            try
            {
                _latestPayloads[topic] = payLoad;

                if (_client.IsConnected)
                {
                    await SendAsync(topic, payLoad, cancellationToken);
                }
            }
            catch (MqttCommunicationException exception)
            {
                _logger.LogWarning("Could not publish on {Topic}, it will be sent after reconnecting: {Reason}",
                    topic, exception.Message);
            }
            finally
            {
                _clientLock.Release();
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (!_client.IsConnected)
                {
                    await ConnectAsync(stoppingToken);
                }

                await Task.Delay(_retryDelay, stoppingToken);
            }
        }

        private async Task ConnectAsync(CancellationToken cancellationToken)
        {
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(_host, _port)
                .WithTimeout(ConnectTimeout)
                .Build();

            try
            {
                // Connecting outside the lock keeps API requests from waiting while the broker is down.
                await _client.ConnectAsync(options, cancellationToken);
                await RepublishAsync(cancellationToken);
                _logger.LogInformation("Connected to MQTT broker {Host}:{Port}", _host, _port);
                _outageLogged = false;
            }
            catch (MqttCommunicationException exception)
            {
                if (!_outageLogged)
                {
                    _logger.LogWarning("MQTT broker {Host}:{Port} is unreachable, retrying every {Seconds}s: {Reason}",
                        _host, _port, _retryDelay.TotalSeconds, exception.Message);
                    _outageLogged = true;
                }
            }
        }

        private async Task RepublishAsync(CancellationToken cancellationToken)
        {
            await _clientLock.WaitAsync(cancellationToken);
            try
            {
                foreach (var (topic, payLoad) in _latestPayloads)
                {
                    await SendAsync(topic, payLoad, cancellationToken);
                }
            }
            finally
            {
                _clientLock.Release();
            }
        }

        private Task SendAsync(string topic, string? payLoad, CancellationToken cancellationToken)
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payLoad)
                .WithRetainFlag()
                .Build();

            return _client.PublishAsync(message, cancellationToken);
        }

        public override void Dispose()
        {
            _client.Dispose();
            _clientLock.Dispose();
            base.Dispose();
        }
    }
}
