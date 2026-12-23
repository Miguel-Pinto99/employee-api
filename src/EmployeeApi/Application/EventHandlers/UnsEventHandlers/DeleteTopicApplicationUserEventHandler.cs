using System.Threading;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class DeleteTopicApplicationUserEventHandler : INotificationHandler<DeleteTopicApplicationUserEvent>
    {
        private readonly IUnsService _unsService;
        public DeleteTopicApplicationUserEventHandler(IUnsService unsService)
        {
            _unsService = unsService;
        }
        public async Task Handle(DeleteTopicApplicationUserEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _unsService.DeleteTopicApplicationUserAsync(applicationUser, cancellationToken);
        }
    }
}
