using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Application.WorkPatterns.Commands.CreateWorkPattern;
using EmployeeApi.Events;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Events.UnsLogicEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;

namespace EmployeeApi.Application.WorkPatterns.Commands.DeleteWorkPattern
{
    public class DeleteWorkPatternHandler : IRequestHandler<DeleteWorkPatternCommand, DeleteWorkPatternResponse>
    {
        private readonly IWorkPatternRepository _repository;
        private readonly IMediator _mediator;

        public DeleteWorkPatternHandler(IWorkPatternRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;

        }

        public async Task<DeleteWorkPatternResponse> Handle(DeleteWorkPatternCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var id = command.Id;
            var deletedWorkPattern = await _repository.DeleteWorkPatternAsync(id, cancellationToken);
            if (deletedWorkPattern != null)
            {
                await _mediator.Publish(new DeleteWorkPatternLogicEvent(deletedWorkPattern), cancellationToken);
            }


            return new DeleteWorkPatternResponse
            {
                WorkPattern = deletedWorkPattern
            };
        }
    }
}
