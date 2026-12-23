using MediatR;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CheckInApplicationUser
{
    public class CheckInApplicationUserCommand : IRequest<CheckInApplicationUserResponse>
    {
        public int Id { get; set; }

        public CheckInApplicationUserCommand(int id)
        {
            Id = id;
        }
    }
}
