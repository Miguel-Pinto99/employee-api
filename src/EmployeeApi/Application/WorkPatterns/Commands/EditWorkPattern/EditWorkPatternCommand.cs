using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using MediatR;

namespace EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern
{
    public class EditWorkPatternCommand : IRequest<EditWorkPatternResponse>
    {
        public Guid Id { get; set; }
        public EditWorkPatternCommandBody Body { get; set; }
        public EditWorkPatternCommand(Guid id, EditWorkPatternCommandBody body)
        {
            Id = id;
            Body = body;
        }
    }
}
