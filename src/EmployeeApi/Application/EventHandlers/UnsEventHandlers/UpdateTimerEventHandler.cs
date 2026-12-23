using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Models;
using EmployeeApi.Timers;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class UpdateTimerEventHandler : INotificationHandler<UpdateTimerEvent>
    {
        private readonly ITimerService _timerService;
        public UpdateTimerEventHandler(ITimerService timerService)
        {
            _timerService = timerService;
        }
        public async Task Handle(UpdateTimerEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.ApplicationUser applicationUser = notification.ApplicationUser;
            await _timerService.CalculateDelayAsync(applicationUser, cancellationToken);
        }




    }
}
