using FluentValidation;

namespace EmployeeApi.Application.Absents.Queries.GetAbsent
{
    public class GetAbsentCommandValidator : AbstractValidator<GetAbsentCommand>
    {
        public GetAbsentCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
