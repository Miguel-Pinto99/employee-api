using EmployeeApi.Application.WorkPatterns.Commands.CreateWorkPattern;
using EmployeeApi.Models;
using FluentValidation.TestHelper;
using Xunit;

namespace EmployeeApi.Tests.Application.WorkPatterns.Commands.CreateWorkPattern
{
    public class CreateWorkPatternCommandBodyValidatorTests
    {
        private readonly WorkPatternPartValidator _validator;

        public CreateWorkPatternCommandBodyValidatorTests()
        {
            _validator = new WorkPatternPartValidator();
        }

        [Fact(DisplayName = "Body when StartTimePart is lower than EndTimePart should have error")]
        public void StartTimeLowerThanEndTime_ShouldHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(-1),
                EndTime = TimeSpan.FromHours(2),
                Day = DateTime.Today.Date.DayOfWeek
            };
            _validator.TestValidate(part).ShouldHaveValidationErrorFor(command => command.StartTime);
        }

        [Fact(DisplayName = "Body when StartTimePart is higher than EndTimePart should have error")]
        public void StartTimeHigherThanEndTime_ShouldHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(3),
                EndTime = TimeSpan.FromHours(2),
                Day = DateTime.Today.Date.DayOfWeek
            };
            _validator.TestValidate(part).ShouldHaveValidationErrorFor(command => command.EndTime);
        }

        [Fact(DisplayName = "Body when EndTimePart is higher than 24h should have error")]
        public void EndTimeHigherThan24h_ShouldHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(1),
                EndTime = TimeSpan.FromHours(25),
                Day = DateTime.Today.Date.DayOfWeek
            };
            _validator.TestValidate(part).ShouldHaveValidationErrorFor(command => command.EndTime);
        }

        [Fact(DisplayName = "Body when Day is Sunday should not have error")]
        public void DayIsSunday_ShouldNotHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(1),
                EndTime = TimeSpan.FromHours(23),
                Day = DayOfWeek.Sunday,
            };
            _validator.TestValidate(part).ShouldNotHaveAnyValidationErrors();
        }

        [Fact(DisplayName = "Body when Day is not a day of the week should have error")]
        public void DayIsNotADayOfTheWeek_ShouldHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(1),
                EndTime = TimeSpan.FromHours(23),
                Day = (DayOfWeek)7,
            };
            _validator.TestValidate(part).ShouldHaveValidationErrorFor(command => command.Day);
        }

    }
}
