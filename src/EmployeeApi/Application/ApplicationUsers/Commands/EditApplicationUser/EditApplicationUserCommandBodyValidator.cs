using EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser;
using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser;

public class EditApplicationUserCommandBodyValidator : AbstractValidator<EditApplicationUserCommandBody>
{
    public EditApplicationUserCommandBodyValidator()
    {

        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.OfficeLocation).NotEmpty();
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.EmployeeNumber).NotEmpty();
        RuleFor(x => x.SamAccountName).NotEmpty();
    }
}
