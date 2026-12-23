using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using MediatR;


namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class PublishCheckInEventHandler : INotificationHandler<PublishCheckInEvent>
    {

        private readonly IUnsService _unsService;

        public PublishCheckInEventHandler(IUnsService unsService)
        {
            _unsService = unsService;
        }

        public async Task Handle(PublishCheckInEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            var now = DateTime.UtcNow;
            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _unsService.PublishCheckInAsync(applicationUser, now, cancellationToken);
        }


    }
}
