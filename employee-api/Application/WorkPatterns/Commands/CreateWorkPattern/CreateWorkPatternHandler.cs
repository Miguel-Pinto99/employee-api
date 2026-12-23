using MediatR;
using employee_api.Application.WorkPatterns.Queries.GetWorkPattern;
using employee_api.Events.UnsEvents;
using employee_api.Events.UnsLogicEvents;
using employee_api.Infrastructure;
using employee_api.Models;
using employee_api.Persistence;

namespace employee_api.Application.WorkPatterns.Commands.CreateWorkPattern
{
    public class CreateWorkPatternHandler : IRequestHandler<CreateWorkPatternCommand, CreateWorkPatternResponse>
    {
        private readonly IWorkPatternRepository _repository;
        private readonly IMediator _mediator;

        public CreateWorkPatternHandler(IWorkPatternRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;

        }

        public async Task<CreateWorkPatternResponse> Handle(CreateWorkPatternCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var workPattern = new WorkPattern
            {
                UserId = command.UserId,
                StartDate = command.Body.StartDate,
                EndDate = command.Body.EndDate,
                Parts = command.Body.Parts
            };

            var createdWorkPattern = await _repository.CreateWorkPatternAsync(workPattern, cancellationToken);
            if (createdWorkPattern != null)
            {
                await _mediator.Publish(new CreateWorkPatternLogicEvent(createdWorkPattern), cancellationToken);
            }

            return new CreateWorkPatternResponse
            {
                WorkPattern = createdWorkPattern
            };
        }
    }
}
