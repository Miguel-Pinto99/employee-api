using employee_api.Infrastructure;
using employee_api.Persistence;
using employee_api.Timers;

namespace employee_api.Workers
{
    /// <summary>
    /// Publishes the current state of the database once at startup and starts the timers.
    /// </summary>
    public class UnsWorker : BackgroundService
    {
        private readonly IUnsService _unsService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ITimerService _timerService;

        public UnsWorker(IUnsService unsService,
            IServiceProvider serviceProvider,
            ITimerService timerService)
        {
            _unsService = unsService;
            _serviceProvider = serviceProvider;
            _timerService = timerService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var applicationUsersRepository = scope.ServiceProvider.GetRequiredService<IApplicationUsersRepository>();
            var workPatternRepository = scope.ServiceProvider.GetRequiredService<IWorkPatternRepository>();
            var absentRepository = scope.ServiceProvider.GetRequiredService<IAbsentRepository>();

            var users = await applicationUsersRepository.GetAllApplicationUserAsync(stoppingToken);
            // Loading the work patterns in the same context also fills user.WorkPatterns.
            await workPatternRepository.GetAllWorkPatternsAsync(stoppingToken);
            var locations = await applicationUsersRepository.GetAllLocationsAsync(stoppingToken);
            var absents = await absentRepository.GetAllAbsentAsync(stoppingToken);

            await _timerService.SetInitialAbsentAsync(absents, stoppingToken);
            await _timerService.SetInitialTimerAsync(users, stoppingToken);
            await _unsService.CallEachCheckInAsync(users, DateTime.UtcNow, stoppingToken);
            await _unsService.PostAllLocationAsync(locations, stoppingToken);
            await _unsService.CallEachApplicationUserAsync(users, stoppingToken);
        }
    }
}
