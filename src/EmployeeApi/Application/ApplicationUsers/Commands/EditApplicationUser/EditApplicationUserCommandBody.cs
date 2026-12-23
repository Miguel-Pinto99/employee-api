using MediatR;

namespace EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser
{
    public class EditApplicationUserCommandBody
    {
        public string? FirstName { get; set; }
        public string? OfficeLocation { get; set; }
        public string? Email { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? SamAccountName { get; set; }
    }
}
