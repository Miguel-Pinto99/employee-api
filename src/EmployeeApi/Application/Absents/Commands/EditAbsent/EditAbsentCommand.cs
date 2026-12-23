using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using MediatR;

namespace EmployeeApi.Application.Absents.Commands.EditAbsent
{
    public class EditAbsentCommand : IRequest<EditAbsentResponse>
    {
        public Guid Id { get; set; }
        public EditAbsentCommandBody Body { get; set; }
        public EditAbsentCommand(Guid id, EditAbsentCommandBody body)
        {
            Id = id;
            Body = body;
        }
    }
}
