using EmployeeApi.Application.Absents.Commands.CreateAbsent;
using EmployeeApi.Application.Absents.Commands.DeleteAbsent;
using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Events;
using EmployeeApi.Events.AbsentLogicEvents;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;

namespace EmployeeApi.Application.Absents.Commands.DeleteAbsent
{
    public class DeleteAbsentHandler : IRequestHandler<DeleteAbsentCommand, DeleteAbsentResponse>
    {
        private readonly IAbsentRepository _repository;
        private readonly IMediator _mediator;

        public DeleteAbsentHandler(IAbsentRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;

        }

        public async Task<DeleteAbsentResponse> Handle(DeleteAbsentCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var id = command.Id;
            var deletedAbsent = await _repository.DeleteAbsentAsync(id, cancellationToken);

            if (deletedAbsent != null)
            {
                await _mediator.Publish(new AbsentLogicEvent(deletedAbsent), cancellationToken);
            }


            return new DeleteAbsentResponse
            {
                Absent = deletedAbsent
            };
        }
    }
}
