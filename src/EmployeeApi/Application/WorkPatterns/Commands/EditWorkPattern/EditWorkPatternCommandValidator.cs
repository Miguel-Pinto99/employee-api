using EmployeeApi.Application.WorkPatterns.Commands.CreateWorkPattern;
using FluentValidation;

namespace EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern
{
    public class EditWorkPatternCommandValidator : AbstractValidator<EditWorkPatternCommand>
    {
        public EditWorkPatternCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Body).SetValidator(new EditWorkPatternCommandBodyValidator());
        }
    }
}
