using EmployeeApi.Application.ApplicationUsers.Queries.GetLocation;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Events.UnsLogicEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsLogicEventHandlers
{
    public class DeleteApplicationUserUnsLogicEventHandler : INotificationHandler<DeleteApplicationUserLogicEvent>
    {
        private readonly IMediator _mediator;
        public DeleteApplicationUserUnsLogicEventHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task Handle(DeleteApplicationUserLogicEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser deletedUser = notification.ApplicationUser;
            UsersEachLocation usersEachLocation = notification.UsersEachLocation;

            if (deletedUser != null)
            {

                var eventDeleteTopicApplicationUser = new DeleteTopicApplicationUserEvent(deletedUser);
                await _mediator.Publish(eventDeleteTopicApplicationUser, cancellationToken);

                if (usersEachLocation is not null)
                {
                    var officeLocation = usersEachLocation.OfficeLocation;

                    var eventPublishLocation = new PublishLocationEvent(usersEachLocation, officeLocation);
                    await _mediator.Publish(eventPublishLocation, cancellationToken);
                }

                var eventDeleteTimer = new RemoveTimerEvent(deletedUser);
                await _mediator.Publish(eventDeleteTimer, cancellationToken);
            }
        }




    }
}
