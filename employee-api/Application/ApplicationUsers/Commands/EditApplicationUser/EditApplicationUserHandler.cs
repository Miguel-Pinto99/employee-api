using MediatR;
using employee_api.Application.ApplicationUsers.Queries.EditApplicationUser;
using employee_api.Application.ApplicationUsers.Queries.GetApplicationUser;
using employee_api.Application.ApplicationUsers.Queries.GetLocation;
using employee_api.Models;
using employee_api.Persistence;
using employee_api.Events;
using employee_api.Application.ApplicationUsers.Commands.DeleteApplicationUser;
using employee_api.Events.UnsEvents;
using employee_api.Events.UnsLogicEvents;

namespace employee_api.Application.ApplicationUsers.Commands.EditApplicationUser
{
    public class EditApplicationUserHandler : IRequestHandler<EditApplicationUserCommand, EditApplicationUserResponse>
    {
        private readonly IApplicationUsersRepository _repository;
        private readonly IMediator _mediator;

        public EditApplicationUserHandler(IApplicationUsersRepository repository, 
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<EditApplicationUserResponse> Handle(EditApplicationUserCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            // Read without tracking so it still holds the old values after the update.
            var oldUser = await _repository.GetApplicationUserAsync(command.Id, false, cancellationToken);
            var user = new Models.ApplicationUser
            {
                Id = command.Id,
                FirstName = command.Body.FirstName,
                OfficeLocation = command.Body.OfficeLocation,
                Email = command.Body.Email,
                EmployeeNumber = command.Body.EmployeeNumber,
                SAMAcountName = command.Body.SamAccountName,
                // The request has no check-in state, so the stored one must be kept.
                CheckedIn = oldUser?.CheckedIn ?? false
            };
            var newUser = await _repository.UpdateApplicationUserAsync(user, cancellationToken);
            if (newUser != null)
            {
                await _mediator.Publish(new EditApplicationUserLogicEvent(newUser, oldUser), cancellationToken);
            }
            return new EditApplicationUserResponse
            {
                ApplicationUser = newUser
            };
        }
    }
}
