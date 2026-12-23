using EmployeeApi.Application.Absents.Commands.EditAbsent;
using FluentValidation;

namespace EmployeeApi.Application.Absents.Commands.EditAbsent
{
    public class EditAbsentCommandValidator : AbstractValidator<EditAbsentCommand>
    {
        public EditAbsentCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Body).SetValidator(new EditAbsentCommandBodyValidator());
        }
    }
}
