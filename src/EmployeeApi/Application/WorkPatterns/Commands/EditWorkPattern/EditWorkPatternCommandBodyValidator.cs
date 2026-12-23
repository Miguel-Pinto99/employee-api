using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using EmployeeApi.Models;
using FluentValidation;

namespace EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;

public class EditWorkPatternCommandBodyValidator : AbstractValidator<EditWorkPatternCommandBody>
{
    public EditWorkPatternCommandBodyValidator()
    {

        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
        RuleFor(x => x.Parts).NotEmpty();
        RuleForEach(x => x.Parts)
            .SetValidator(new WorkPatternPartValidator());
    }
}
public class WorkPatternPartValidator : AbstractValidator<WorkPatternPart>
{
    public WorkPatternPartValidator()
    {
        RuleFor(x => x.StartTime).GreaterThanOrEqualTo(TimeSpan.Zero);
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime);
        RuleFor(x => x.EndTime).LessThan(TimeSpan.FromDays(1));
        RuleFor(x => x.Day).IsInEnum();
    }
}
