using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CheckOutApplicationUser
{
    public class CheckOutApplicationUserCommandValidator : AbstractValidator<CheckOutApplicationUserCommand>
    {
        public CheckOutApplicationUserCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
