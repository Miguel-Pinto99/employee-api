using EmployeeApi.Application.ApplicationUsers.Queries.GetAllLocation;
using EmployeeApi.Application.WorkPatterns.Queries.GetAllWorkPattern;
using FluentValidation.TestHelper;
using Xunit;

namespace EmployeeApi.Tests.Application.ApplicationUsers.Queries.GetAllLocation
{
    public class GetAllLocationsCommandValidatorTests
    {
        private GetAllLocationCommandValidator _validator;

        public GetAllLocationsCommandValidatorTests()
        {
            _validator = new GetAllLocationCommandValidator();
        }

        [Fact(DisplayName = "when create a command should not have error")]
        public void Command_WhenCreated_ShouldNotHaveError()
        {
            var command = new GetAllLocationCommand();
            _validator.TestValidate(command).ShouldNotHaveValidationErrorFor(command => command);
        }
    }
}
