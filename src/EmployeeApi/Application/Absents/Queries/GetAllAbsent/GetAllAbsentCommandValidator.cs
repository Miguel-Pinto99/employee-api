using FluentValidation;

namespace EmployeeApi.Application.Absents.Queries.GetAllAbsent
{
    public class GetAllAbsentCommandValidator : AbstractValidator<GetAllAbsentCommand>
    {
        public GetAllAbsentCommandValidator()
        {
        }
    }
}
