using System.Text;
using System.Text.Json;
using employee_front_end.Event;
using employee_front_end.Model;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Exceptions;

namespace employee_front_end.Infrastructure
{
    /// <summary>
    /// Keeps a subscription to the broker and holds the latest state received from it.
    /// </summary>
    public class UnsService : BackgroundService
    {
        private readonly UnsEvents _unsEvents;
        private readonly ILogger<UnsService> _logger;
        private readonly string _host;
        private readonly int _port;
        private readonly TimeSpan _retryDelay;
        private readonly object _stateLock = new();
        private readonly Dictionary<string, ApplicationUser> _users = new();
        private readonly Dictionary<string, HashSet<string>> _locations = new();
        private bool _outageLogged;

        public UnsService(UnsEvents unsEvents, IConfiguration configuration, ILogger<UnsService> logger)
        {
            _unsEvents = unsEvents;
            _logger = logger;
            _host = configuration.GetValue("Mqtt:Host", "localhost")!;
            _port = configuration.GetValue("Mqtt:Port", 1883);
            _retryDelay = TimeSpan.FromSeconds(configuration.GetValue("Mqtt:RetrySeconds", 5.0));
        }

        public List<ApplicationUser> GetUsers()
        {
            lock (_stateLock)
            {
                return _users.Values.OrderBy(x => x.PersonalInfo.Name).ToList();
            }
        }

        public List<ApplicationUser> GetUsersAtLocation(string location)
        {
            lock (_stateLock)
            {
                return _locations.TryGetValue(location, out var ids)
                    ? GetUsers().Where(x => ids.Contains(x.Id)).ToList()
                    : new List<ApplicationUser>();
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new MqttFactory();
            using var client = factory.CreateMqttClient();
            client.ApplicationMessageReceivedAsync += message =>
            {
                var payload = Encoding.UTF8.GetString(message.ApplicationMessage.PayloadSegment);
                HandleMessage(message.ApplicationMessage.Topic, payload);
                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(_host, _port)
                .WithTimeout(TimeSpan.FromSeconds(5))
                .Build();
            var subscriptions = factory.CreateSubscribeOptionsBuilder()
                .WithTopicFilter(f => f.WithTopic("users/#"))
                .WithTopicFilter(f => f.WithTopic("locations/#"))
                .Build();

            while (!stoppingToken.IsCancellationRequested)
            {
                if (!client.IsConnected)
                {
                    try
                    {
                        await client.ConnectAsync(options, stoppingToken);
                        // The broker resends every retained topic, so anything deleted meanwhile must be dropped.
                        Clear();
                        await client.SubscribeAsync(subscriptions, stoppingToken);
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

                await Task.Delay(_retryDelay, stoppingToken);
            }
        }

        private void Clear()
        {
            lock (_stateLock)
            {
                _users.Clear();
                _locations.Clear();
            }
        }

        private void HandleMessage(string topic, string payload)
        {
            try
            {
                lock (_stateLock)
                {
                    var levels = topic.Split('/', 3);
                    if (levels.Length < 3)
                    {
                        return;
                    }

                    if (levels[0] == "locations")
                    {
                        _locations[levels[1]] = Deserialize<int>(payload).Select(id => id.ToString()).ToHashSet();
                    }
                    else
                    {
                        UpdateUser(levels[1], levels[2], payload);
                    }
                }
            }
            catch (JsonException exception)
            {
                _logger.LogWarning("Ignored an unreadable message on {Topic}: {Reason}", topic, exception.Message);
                return;
            }

            _unsEvents.CallBackApplicationUsers();
        }

        // An empty payload means the API removed the topic, so it never creates a user.
        private void UpdateUser(string id, string field, string payload)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                if (payload.Length == 0)
                {
                    return;
                }

                user = new ApplicationUser { Id = id };
                _users[id] = user;
            }

            switch (field)
            {
                case "name" when payload.Length == 0:
                    _users.Remove(id);
                    break;
                case "name":
                    user.PersonalInfo.Name = payload;
                    break;
                case "email":
                    user.PersonalInfo.Email = payload;
                    break;
                case "sam_account_name":
                    user.PersonalInfo.SAMAcountName = payload;
                    break;
                case "employee_number":
                    user.PersonalInfo.EmployeeNumber = payload;
                    break;
                case "pvs/checked_in":
                    user.Checked_In = ReadValue(payload);
                    break;
                case "pvs/schedule":
                    user.ScheduleWorkNow = ReadValue(payload);
                    break;
                case "pvs/schedule/shift_today":
                    var shifts = Deserialize<TodayShift>(payload);
                    user.TodayShift = new TodayShift
                    {
                        From = JoinLines(shifts.Select(x => x.From)),
                        Till = JoinLines(shifts.Select(x => x.Till))
                    };
                    break;
                case "pvs/schedule/absent_today":
                    var absents = Deserialize<TodayAbsent>(payload);
                    user.TodayAbsent = new TodayAbsent
                    {
                        From = JoinLines(absents.Select(x => x.From)),
                        Till = JoinLines(absents.Select(x => x.Till)),
                        Reason = JoinLines(absents.Select(x => x.Reason))
                    };
                    break;
            }
        }

        private static List<T> Deserialize<T>(string payload)
            => payload.Length == 0 ? new List<T>() : JsonSerializer.Deserialize<List<T>>(payload) ?? new List<T>();

        private static bool ReadValue(string payload)
        {
            if (payload.Length == 0)
            {
                return false;
            }

            using var document = JsonDocument.Parse(payload);
            return document.RootElement.TryGetProperty("Value", out var value) && value.ValueKind == JsonValueKind.True;
        }

        private static string? JoinLines(IEnumerable<string?> values)
        {
            var lines = values.ToList();
            return lines.Count == 0 ? null : string.Join(Environment.NewLine, lines);
        }
    }
}
