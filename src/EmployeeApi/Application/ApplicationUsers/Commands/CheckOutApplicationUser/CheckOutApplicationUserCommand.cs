using MediatR;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CheckOutApplicationUser
{
    public class CheckOutApplicationUserCommand : IRequest<CheckOutApplicationUserResponse>
    {
        public int Id { get; set; }
        public CheckOutApplicationUserCommand(int id)
        {
            Id = id;
        }
    }
}
