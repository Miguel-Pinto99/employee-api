using EmployeeApi.Application.Absents.Queries.GetAllAbsent;
using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Events.AbsentLogicEvents;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Timers;
using MediatR;

namespace EmployeeApi.Application.EventHandlers.AbsentLogic
{
    public class AbsentLogicEventHandler : INotificationHandler<AbsentLogicEvent>
    {
        private readonly IUnsService _unsService;
        private readonly IMediator _mediator;
        private readonly ITimerService _timerService;

        public AbsentLogicEventHandler(IUnsService unsService
            , IMediator mediator
            , ITimerService timerService)
        {
            _unsService = unsService;
            _mediator = mediator;
            _timerService = timerService;
        }

        public async Task Handle(AbsentLogicEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            Models.Absent absent = notification.Absent;

            var commandGetApplicationUser = new GetApplicationUserCommand(absent.UserId);
            var gotApplicationUser = await _mediator.Send(commandGetApplicationUser, cancellationToken);

            if (gotApplicationUser.ApplicationUser == null)
            {
                return;
            }

            var commandGetAllAbsent = new GetAllAbsentCommand();
            var gotAllAbsentUsers = await _mediator.Send(commandGetAllAbsent, cancellationToken);

            await _unsService.CheckTodayAbsentsAsync(gotAllAbsentUsers.ListAbsent, cancellationToken);
            await _timerService.RemoveAbsentsAsync(gotAllAbsentUsers.ListAbsent, cancellationToken);

            var eventPublishWorkPattern = new PublishWorkPatternEvent(gotApplicationUser.ApplicationUser);
            await _mediator.Publish(eventPublishWorkPattern, cancellationToken);

            await _timerService.ReinitializeTimersAsync(gotApplicationUser.ApplicationUser, cancellationToken);

        }
    }
}
