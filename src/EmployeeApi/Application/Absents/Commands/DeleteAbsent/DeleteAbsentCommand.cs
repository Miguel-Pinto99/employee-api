using EmployeeApi.Application.Absents.Commands.CreateAbsent;
using MediatR;

namespace EmployeeApi.Application.Absents.Commands.DeleteAbsent
{
    public class DeleteAbsentCommand : IRequest<DeleteAbsentResponse>
    {
        public Guid Id { get; set; }

        public DeleteAbsentCommand(Guid id)
        {
            Id = id;
        }

    }
}
