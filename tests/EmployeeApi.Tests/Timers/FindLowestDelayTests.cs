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
            _timerService = new TimerService(null, null, null);
        }
    }
}
