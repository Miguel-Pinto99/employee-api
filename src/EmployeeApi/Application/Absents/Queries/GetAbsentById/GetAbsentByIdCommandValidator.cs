using FluentValidation;

namespace EmployeeApi.Application.Absents.Queries.GetAbsentById
{
    public class GetAbsentByIdCommandValidator : AbstractValidator<GetAbsentByIdCommand>
    {
        public GetAbsentByIdCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
        }
    }
}
