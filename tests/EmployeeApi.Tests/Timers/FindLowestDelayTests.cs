using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Timers;
using FluentAssertions;
using Xunit;

namespace EmployeeApi.Tests.Timers
{
    public class FindLowestDelayTests
    {
        private readonly TimerService _timerService;

        public FindLowestDelayTests()
        {
            _timerService = new TimerService(null, new UnsService(null), null);
        }

        [Fact(DisplayName = "When an absence removes today's shift the next update should be tomorrow's shift")]
        public async Task AbsentAllDay_WaitsForTheNextShift()
        {
            var now = DateTime.UtcNow.Date.AddHours(6);
            var absents = new List<Absent>
            {
                new() { UserId = 1, StartDate = now.Date, EndDate = now.Date.AddDays(3) }
            };
            var workPatterns = new List<WorkPattern>
            {
                new()
                {
                    UserId = 1,
                    StartDate = DateTime.Today,
                    Parts = Enum.GetValues<DayOfWeek>()
                        .Select(day => new WorkPatternPart
                        {
                            Day = day,
                            StartTime = TimeSpan.FromHours(8),
                            EndTime = TimeSpan.FromHours(17)
                        })
                        .ToList()
                }
            };
            await _timerService.SetInitialAbsentAsync(absents, CancellationToken.None);

            var delay = await _timerService.FindLowestDelayAsync(workPatterns, now, CancellationToken.None);

            delay.Should().Be(TimeSpan.FromHours(26));
        }
    }
}
