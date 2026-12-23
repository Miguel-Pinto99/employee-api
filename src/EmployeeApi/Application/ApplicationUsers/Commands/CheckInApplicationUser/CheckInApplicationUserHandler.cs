using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;

namespace EmployeeApi.Application.ApplicationUsers.Commands.CheckInApplicationUser
{
    public class CheckInApplicationUserHandler : IRequestHandler<CheckInApplicationUserCommand, CheckInApplicationUserResponse>
    {
        private readonly IApplicationUsersRepository _repository;
        private readonly IMediator _mediator;

        public CheckInApplicationUserHandler(IApplicationUsersRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;

        }

        public async Task<CheckInApplicationUserResponse> Handle(CheckInApplicationUserCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            int id = command.Id;
            var checkInUser = await _repository.CheckInApplicationUserAsync(id, cancellationToken);
            if (checkInUser != null)
            {
                await _mediator.Publish(new PublishCheckInEvent(checkInUser), cancellationToken);
            }

            return new CheckInApplicationUserResponse
            {
                ApplicationUser = checkInUser
            };
        }
    }
}
