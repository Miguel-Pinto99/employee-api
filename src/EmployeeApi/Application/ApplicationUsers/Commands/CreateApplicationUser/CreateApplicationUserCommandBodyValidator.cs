using EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser;
using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser;

public class CreateApplicationUserCommandBodyValidator : AbstractValidator<CreateApplicationUserCommandBody>
{
    public CreateApplicationUserCommandBodyValidator()
    {

        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.OfficeLocation).NotEmpty();
    }
}
