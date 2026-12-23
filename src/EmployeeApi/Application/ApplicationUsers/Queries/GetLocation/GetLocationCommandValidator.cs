using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Queries.GetLocation
{
    public class GetLocationCommandValidator : AbstractValidator<GetLocationCommand>
    {
        public GetLocationCommandValidator()
        {
            RuleFor(x => x.OfficeLocation).NotEmpty();
        }
    }
}
