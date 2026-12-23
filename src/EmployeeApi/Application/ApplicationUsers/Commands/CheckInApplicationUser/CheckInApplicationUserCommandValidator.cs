using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CheckInApplicationUser
{
    public class CheckInApplicationUserCommandValidator : AbstractValidator<CheckInApplicationUserCommand>
    {
        public CheckInApplicationUserCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
