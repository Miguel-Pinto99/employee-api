using EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser;
using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser
{
    public class EditApplicationUserCommandValidator : AbstractValidator<EditApplicationUserCommand>
    {
        public EditApplicationUserCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Body).SetValidator(new EditApplicationUserCommandBodyValidator());
        }
    }
}
