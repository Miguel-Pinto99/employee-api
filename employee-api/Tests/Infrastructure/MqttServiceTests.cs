using System.Net;
using System.Net.Sockets;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MQTTnet;
using MQTTnet.Server;
using employee_api.Infrastructure;
using Xunit;

namespace employee_api.Tests.Infrastructure
{
    public class MqttServiceTests
    {
        [Fact]
        public async Task MessagesPublishedWithoutBrokerAreSentOnceOneAppears()
        {
            var port = FreePort();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Mqtt:Port"] = port.ToString(),
                    ["Mqtt:RetrySeconds"] = "0.2"
                })
                .Build();
            using var service = new MqttService(configuration, NullLogger<MqttService>.Instance);
            await service.StartAsync(CancellationToken.None);

            await service.PublishOnTopicAsync("old", "users/1/name", CancellationToken.None);
            await service.PublishOnTopicAsync("latest", "users/1/name", CancellationToken.None);

            var received = new TaskCompletionSource<string>();
            var options = new MqttServerOptionsBuilder().WithDefaultEndpoint().WithDefaultEndpointPort(port).Build();
            using var broker = new MqttFactory().CreateMqttServer(options);
            broker.InterceptingPublishAsync += args =>
            {
                received.TrySetResult(Encoding.UTF8.GetString(args.ApplicationMessage.Payload));
                return Task.CompletedTask;
            };
            await broker.StartAsync();

            (await received.Task.WaitAsync(TimeSpan.FromSeconds(30))).Should().Be("latest");

            await service.StopAsync(CancellationToken.None);
            await broker.StopAsync();
        }

        private static int FreePort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }
    }
}
