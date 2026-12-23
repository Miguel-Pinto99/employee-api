using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Models;
using EmployeeApi.Timers;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class StopTimerEventHandler : INotificationHandler<StopTimerEvent>
    {
        private readonly ITimerService _timerService;
        public StopTimerEventHandler(ITimerService timerService)
        {
            _timerService = timerService;
        }
        public async Task Handle(StopTimerEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _timerService.ReinitializeTimersAsync(applicationUser, cancellationToken);
        }
    }
}
