using MediatR;

namespace EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser
{
    public class EditApplicationUserCommand : IRequest<EditApplicationUserResponse>
    {
        public int Id { get; set; }
        public EditApplicationUserCommandBody Body { get; set; }
        public EditApplicationUserCommand(int id, EditApplicationUserCommandBody body)
        {
            Id = id;
            Body = body;
        }
    }
}
