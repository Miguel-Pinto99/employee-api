using FluentValidation;

namespace EmployeeApi.Application.ApplicationUsers.Queries.GetAllApplicationUser
{
    public class GetAllApplicationUserCommandValidator : AbstractValidator<GetAllApplicationUserCommand>
    {
        public GetAllApplicationUserCommandValidator()
        {
        }
    }
}
