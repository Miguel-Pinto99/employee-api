using employee_api.Application.WorkPatterns.Commands.CreateWorkPattern;
using employee_api.Models;
using FluentValidation.TestHelper;
using Xunit;

namespace employee_api.Tests.Application.WorkPatterns.Commands.CreateWorkPattern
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

        [Fact(DisplayName = "Body when EndTimePart is higher than 24h should have error")]
        public void DayIsEmpty_ShouldHaveError()
        {
            var part = new WorkPatternPart
            {
                StartTime = TimeSpan.FromHours(1),
                EndTime = TimeSpan.FromHours(23),
                Day = new DayOfWeek(),
            };
            _validator.TestValidate(part).ShouldHaveValidationErrorFor(command => command.Day);
        }

    }
}
