using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class PublishWorkPatternEventHandler : INotificationHandler<PublishWorkPatternEvent>
    {
        private readonly IUnsService _unsService;

        public PublishWorkPatternEventHandler(IUnsService unsService)
        {
            _unsService = unsService;
        }

        public async Task Handle(PublishWorkPatternEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _unsService.CallListWorkPatternAsync(applicationUser, cancellationToken);
        }
    }
}
