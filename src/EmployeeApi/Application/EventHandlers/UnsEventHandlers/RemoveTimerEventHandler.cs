using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Models;
using EmployeeApi.Timers;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class RemoveTimerEventHandler : INotificationHandler<RemoveTimerEvent>
    {
        private readonly ITimerService _timerService;
        public RemoveTimerEventHandler(ITimerService timerService)
        {
            _timerService = timerService;
        }
        public async Task Handle(RemoveTimerEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _timerService.RemoveTimersAsync(applicationUser, cancellationToken);
        }




    }
}
