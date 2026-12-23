using MediatR;
using employee_api.Application.ApplicationUsers.Queries.GetApplicationUser;
using employee_api.Events;
using employee_api.Events.UnsLogicEvents;
using employee_api.Infrastructure;
using employee_api.Models;
using employee_api.Persistence;

namespace employee_api.Application.WorkPatterns.Commands.EditWorkPattern
{
    public class EditWorkPatternHandler : IRequestHandler<EditWorkPatternCommand, EditWorkPatternResponse>
    {
        private readonly IWorkPatternRepository _repository;
        private readonly IMediator _mediator;

        public EditWorkPatternHandler(IWorkPatternRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;

        }

        public async Task<EditWorkPatternResponse> Handle(EditWorkPatternCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var workPattern = new WorkPattern
            {
                Id = command.Id,
                StartDate = command.Body.StartDate,
                EndDate = command.Body.EndDate,
                Parts = command.Body.Parts
            };

            var updatedWP = await _repository.UpdateWorkPatternAsync(workPattern, cancellationToken);

            if (updatedWP != null)
            {
                // Republishes the schedule and restarts the user's timer.
                await _mediator.Publish(new EditWorkPatternLogicEvent(updatedWP), cancellationToken);
            }
            return new EditWorkPatternResponse
            {
                WorkPattern = updatedWP
            };
        }
    }
}
