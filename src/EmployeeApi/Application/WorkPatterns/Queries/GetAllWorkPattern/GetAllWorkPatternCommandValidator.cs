using FluentValidation;

namespace EmployeeApi.Application.WorkPatterns.Queries.GetAllWorkPattern
{
    public class GetAllWorkPatternCommandValidator : AbstractValidator<GetAllWorkPatternCommand>
    {
        public GetAllWorkPatternCommandValidator()
        {
        }
    }
}
