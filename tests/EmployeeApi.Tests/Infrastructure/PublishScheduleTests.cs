using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using FluentAssertions;
using Moq;
using Newtonsoft.Json;
using Xunit;

namespace EmployeeApi.Tests.Infrastructure
{
    public class PublishScheduleTests
    {
        private const int UserId = 1;
        private readonly Dictionary<string, string> _published = new();
        private readonly UnsService _unsService;

        public PublishScheduleTests()
        {
            var mqttService = new Mock<IMqttService>();
            mqttService
                .Setup(x => x.PublishOnTopicAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((payload, topic, _) => _published[topic] = payload)
                .Returns(Task.CompletedTask);
            _unsService = new UnsService(mqttService.Object);
        }

        [Fact(DisplayName = "A work pattern without an end date should publish today's shift")]
        public async Task WorkPatternWithoutEndDate_PublishesTodaysShift()
        {
            await _unsService.CallListWorkPatternAsync(UserWithShiftToday(endDate: null), CancellationToken.None);

            var shift = Published<TodaySchedule>("shift_today").Should().ContainSingle().Subject;
            shift.From.Should().Be(TimeSpan.FromHours(8));
            shift.Till.Should().Be(TimeSpan.FromHours(17));
        }

        [Fact(DisplayName = "The first day of an absence over several days should be published and remove the shift")]
        public async Task FirstDayOfLongAbsence_IsPublishedAndRemovesTheShift()
        {
            var absents = new List<Absent>
            {
                new()
                {
                    UserId = UserId,
                    StartDate = DateTime.UtcNow.Date,
                    EndDate = DateTime.UtcNow.Date.AddDays(3),
                    Description = "Holiday"
                }
            };

            await _unsService.CheckTodayAbsentsAsync(absents, CancellationToken.None);
            await _unsService.CallListWorkPatternAsync(UserWithShiftToday(DateTime.Today.AddYears(1)), CancellationToken.None);

            Published<AbsentPayLoad>("absent_today").Should().ContainSingle().Which.Reason.Should().Be("Holiday");
            Published<TodaySchedule>("shift_today").Should().BeEmpty();
        }

        private List<T> Published<T>(string topic)
            => JsonConvert.DeserializeObject<List<T>>(_published[$"users/{UserId}/pvs/schedule/{topic}"])!;

        private static ApplicationUser UserWithShiftToday(DateTime? endDate) => new()
        {
            Id = UserId,
            WorkPatterns = new List<WorkPattern>
            {
                new()
                {
                    UserId = UserId,
                    StartDate = DateTime.Today,
                    EndDate = endDate,
                    Parts = new List<WorkPatternPart>
                    {
                        new()
                        {
                            Day = DateTime.Today.DayOfWeek,
                            StartTime = TimeSpan.FromHours(8),
                            EndTime = TimeSpan.FromHours(17)
                        }
                    }
                }
            }
        };
    }
}
