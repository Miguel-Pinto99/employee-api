using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using FluentValidation;

namespace EmployeeApi.Application.Absents.Commands.EditAbsent
{
    public class EditAbsentCommandBodyValidator : AbstractValidator<EditAbsentCommandBody>
    {
        public EditAbsentCommandBodyValidator()
        {

            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
        }
    }
}
