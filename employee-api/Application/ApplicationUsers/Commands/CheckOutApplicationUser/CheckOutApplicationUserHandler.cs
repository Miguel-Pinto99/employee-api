using MediatR;
using employee_api.Events.UnsEvents;
using employee_api.Persistence;

namespace employee_api.Application.ApplicationUsers.Queries.CheckOutApplicationUser
{
    public class CheckOutApplicationUserHandler : IRequestHandler<CheckOutApplicationUserCommand, CheckOutApplicationUserResponse>
    {
        private readonly IApplicationUsersRepository _repository;
        private readonly IMediator _mediator;

        public CheckOutApplicationUserHandler(IApplicationUsersRepository repository, 
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<CheckOutApplicationUserResponse> Handle(CheckOutApplicationUserCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }
            
            int id = command.Id;
            var checkOutUser = await _repository.CheckOutApplicationUserAsync(id, cancellationToken);

            if (checkOutUser != null)
            {
                await _mediator.Publish(new PublishCheckInEvent(checkOutUser), cancellationToken);
            }

            return new CheckOutApplicationUserResponse
            {
                ApplicationUser = checkOutUser
            };
        }
    }
}
