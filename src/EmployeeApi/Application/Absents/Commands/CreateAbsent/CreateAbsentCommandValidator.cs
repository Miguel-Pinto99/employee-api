using FluentValidation;

namespace EmployeeApi.Application.Absents.Commands.CreateAbsent
{
    public class CreateAbsentCommandValidator : AbstractValidator<CreateAbsentCommand>
    {
        public CreateAbsentCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Body).SetValidator(new CreateAbsentCommandBodyValidator());
        }
    }
}
