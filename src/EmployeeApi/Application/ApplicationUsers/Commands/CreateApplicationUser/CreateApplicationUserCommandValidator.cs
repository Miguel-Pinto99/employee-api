using EmployeeApi.Application.Absents.Commands.CreateAbsent;
using EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser;
using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser
{
    public class CreateApplicationUserCommandValidator : AbstractValidator<CreateApplicationUserCommand>
    {
        public CreateApplicationUserCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Body).SetValidator(new CreateApplicationUserCommandBodyValidator());
        }
    }
}
