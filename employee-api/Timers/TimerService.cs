using employee_api.Models;
using employee_api.Infrastructure;
using employee_api.Persistence;
using employee_api.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Newtonsoft.Json.Linq;
using employee_api.Application.ApplicationUsers.Queries.GetApplicationUser;
using employee_api.Application.WorkPatterns.Queries.GetAllWorkPattern;
using employee_api.Events.UnsEvents;
using employee_api.Infrastructure;
using employee_api.Models;
using employee_api.Persistence;

namespace employee_api.Timers
{
    public class TimerService : ITimerService, IDisposable
    {
        private readonly Dictionary<int, DateTime> _usersWithNextUpdateTime = new();
        private readonly IMediator _mediator;
        private readonly IUnsService _unsService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IAbsentRepository _AbsentRepository;

        private Task _taskTimers;
        private Task _taskAbsents;
        private CancellationTokenSource _cancellationTokenSourceTimers = new();
        private CancellationTokenSource _cancellationTokenSourceAbsents = new();
        private List<Absent> _listAllAbsents = new List<Absent>();

        public TimerService(IMediator mediator,
            IUnsService unsService,
            IServiceProvider serviceProvider)
        {
            _mediator = mediator;
            _unsService = unsService;
            _serviceProvider = serviceProvider;
        }

        public async Task SetAbsentsAsync(List<Absent> listAllAbsents, CancellationToken token)
        {
            while (true)
            {
                _listAllAbsents = listAllAbsents;
                await _unsService.CheckTodayAbsentsAsync(listAllAbsents, token);

                // Today's absences have to be evaluated again at midnight (UTC).
                await Task.Delay(TimeSpan.FromDays(1) - DateTime.UtcNow.TimeOfDay, token);

                using var scope = _serviceProvider.CreateScope();
                var absentRepository = scope.ServiceProvider.GetRequiredService<IAbsentRepository>();
                listAllAbsents = await absentRepository.GetAllAbsentAsync(token);
            }
        }

        public async Task SetInitialAbsentAsync(List<Absent> listAllAbsents, CancellationToken cancellationToken)
        {
            var token = _cancellationTokenSourceAbsents.Token;
            _taskAbsents = SetAbsentsAsync(listAllAbsents, token);
        }
        public async Task RemoveAbsentsAsync(List<Absent> listAllAbsents, CancellationToken cancellationToken)
        {
            _cancellationTokenSourceAbsents.Cancel();
            _cancellationTokenSourceAbsents.Dispose();
            _cancellationTokenSourceAbsents = new CancellationTokenSource();


            var token = _cancellationTokenSourceAbsents.Token;
            _taskAbsents = SetAbsentsAsync(listAllAbsents, token);
        }

        public async Task SetInitialTimerAsync(List<ApplicationUser> applicationUsers, CancellationToken cancellationToken)
        {
            var token = _cancellationTokenSourceTimers.Token;
            foreach (var applicationUser in applicationUsers)
            {
                await CalculateDelayWithoutSettingTaskAsync(applicationUser, token);
            }
            _taskTimers = WaitForNextShiftAsync(token);
        }
        public async Task CalculateDelayWithoutSettingTaskAsync(ApplicationUser applicationUser, CancellationToken token)
        {
            DateTime now = DateTime.UtcNow;
            TimeSpan lowestDelay = await FindLowestDelayAsync(applicationUser.WorkPatterns, now, token);
            _usersWithNextUpdateTime[applicationUser.Id] = now + lowestDelay;
        }
        public async Task CalculateDelayAsync(ApplicationUser applicationUser, CancellationToken token)
        {
            await CalculateDelayWithoutSettingTaskAsync(applicationUser, token);
            await _mediator.Publish(new PublishWorkPatternEvent(applicationUser), token);
            _taskTimers = WaitForNextShiftAsync(token);
        }
        public async Task WaitForNextShiftAsync(CancellationToken token)
        {
            while (_usersWithNextUpdateTime.Count > 0)
            {
                var (userId, nextShift) = _usersWithNextUpdateTime.MinBy(x => x.Value);

                // Task.Delay cannot wait for years, so long waits are split into days.
                TimeSpan delay = nextShift - DateTime.UtcNow;
                if (delay > TimeSpan.FromDays(1))
                {
                    await Task.Delay(TimeSpan.FromDays(1), token);
                    continue;
                }

                // The extra second makes sure the shift boundary has really passed.
                await Task.Delay((delay > TimeSpan.Zero ? delay : TimeSpan.Zero) + TimeSpan.FromSeconds(1), token);

                using var scope = _serviceProvider.CreateScope();
                var applicationUsersRepository = scope.ServiceProvider.GetRequiredService<IApplicationUsersRepository>();
                var user = await applicationUsersRepository.GetApplicationUserAsync(userId, token);
                if (user is null)
                {
                    _usersWithNextUpdateTime.Remove(userId);
                    continue;
                }

                await _mediator.Publish(new PublishWorkPatternEvent(user), token);
                await CalculateDelayWithoutSettingTaskAsync(user, token);
            }
        }
        public async Task ReinitializeTimersAsync(ApplicationUser applicationUser, CancellationToken cancellationToken)
        {
            _cancellationTokenSourceTimers.Cancel();
            try
            {
                if (_taskTimers != null)
                    await _taskTimers;
            }
            catch (OperationCanceledException)
            {
                // Expected: the previous wait was cancelled above.
            }
            _cancellationTokenSourceTimers.Dispose();
            _cancellationTokenSourceTimers = new CancellationTokenSource();


            var token = _cancellationTokenSourceTimers.Token;
            _taskTimers = CalculateDelayAsync(applicationUser, token);
        }
        public async Task RemoveTimersAsync(ApplicationUser applicationUser, CancellationToken cancellationToken)
        {
            _cancellationTokenSourceTimers.Cancel();
            _cancellationTokenSourceTimers.Dispose();
            _cancellationTokenSourceTimers = new CancellationTokenSource();

            var token = _cancellationTokenSourceTimers.Token;
            await RemoveDelayAsync(applicationUser, token);
        }
        public async Task RemoveDelayAsync(ApplicationUser applicationUser, CancellationToken token)

        {
            int id = applicationUser.Id;
            _usersWithNextUpdateTime.Remove(id);
            _taskTimers = WaitForNextShiftAsync(token);

        }
        public async Task<TimeSpan> FindLowestDelayAsync(List<WorkPattern> listWorkPatterns, DateTime now, CancellationToken cancellationToken)

        {
            List<TimeSpan> delays = new();
            if (listWorkPatterns != null)
            {
                foreach (var workPattern in listWorkPatterns)
                {
                    int userId = listWorkPatterns[0].UserId;
                    bool insideWorkPattern = await CheckIfInsideWorkPatternAsync(workPattern, cancellationToken);
                    if (insideWorkPattern)
                    {
                        List<WorkPatternPart> listWorkPatternWorkPatterns = workPattern.Parts;

                        DayOfWeek dayNextShift = new DayOfWeek();

                        for (int dayIndex = 0; dayIndex < 8; dayIndex++)
                        {
                            dayNextShift = now.AddDays(dayIndex).DayOfWeek;
                            var nextListWorkPatterns = listWorkPatternWorkPatterns.FindAll(y => y.Day == dayNextShift);
                            if (nextListWorkPatterns.Any())
                            {

                                List<Absent> listAbsentPerDay = _listAllAbsents
                                .Where(x => x.StartDate.Date == now.Date.AddDays(dayIndex))
                                .Where(y => y.UserId == userId)
                                .ToList();

                                nextListWorkPatterns = await CheckAbsentAndOverLapAsync(listWorkPatternWorkPatterns, listAbsentPerDay, nextListWorkPatterns, userId, cancellationToken);
                                int countWorkPatterns = nextListWorkPatterns.Count;

                                foreach (var part in nextListWorkPatterns)
                                {
                                    TimeSpan nowTimeOfDay = now.TimeOfDay;
                                    DayOfWeek nowDayOfWeek = now.DayOfWeek;
                                    TimeSpan start = part.StartTime;
                                    TimeSpan end = part.EndTime;

                                    if (dayIndex == 0)
                                    {
                                        if ((nowTimeOfDay <= start))
                                        {
                                            delays.Add(TimeSpan.FromDays(dayIndex) + start - nowTimeOfDay);
                                        }
                                        else if ((nowTimeOfDay < end) & (nowTimeOfDay >= start))
                                        {
                                            delays.Add(TimeSpan.FromDays(dayIndex) + end - nowTimeOfDay);
                                        }
                                        else if ((nowTimeOfDay >= end))
                                        {
                                            TimeSpan beginNextShift = await FindNextPartJumpOneDayAsync(dayIndex, listWorkPatternWorkPatterns, now, cancellationToken);
                                            delays.Add(TimeSpan.FromHours(24) - nowTimeOfDay + beginNextShift);
                                        }
                                    }
                                    else
                                    {
                                        TimeSpan beginNextShift = await FindNextPartAsync(dayIndex, listWorkPatternWorkPatterns, now, cancellationToken);
                                        delays.Add(TimeSpan.FromHours(24) - nowTimeOfDay + beginNextShift);
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
            }

            TimeSpan lowestDelay = delays.Any() ? delays.Min() : TimeSpan.FromSeconds(999999999);

            return lowestDelay;
        }
        private async Task<TimeSpan> FindNextPartAsync(int dayIndex, List<WorkPatternPart> listWorkPatternWorkPatterns, DateTime now, CancellationToken cancellationToken)
        {
            TimeSpan lowestStart = TimeSpan.FromHours(24);
            DayOfWeek dayNextNextShift = new DayOfWeek();
            int index = 0;
            for (index = dayIndex; index < 8; index++)
            {
                dayNextNextShift = now.AddDays(index).DayOfWeek;
                var nextNextListWorkPatterns = listWorkPatternWorkPatterns.FindAll(x => x.Day == dayNextNextShift);
                if (nextNextListWorkPatterns.Any())
                {
                    foreach (var part in nextNextListWorkPatterns)
                    {
                        TimeSpan nowTimeOfDay = now.TimeOfDay;
                        TimeSpan start = part.StartTime;
                        TimeSpan end = part.EndTime;

                        if (start < lowestStart)
                        {
                            lowestStart = start;
                        }
                    }
                    break;
                }
            }
            return (lowestStart + TimeSpan.FromDays(index - 1));
        }
        private async Task<TimeSpan> FindNextPartJumpOneDayAsync(int dayIndex, List<WorkPatternPart> listWorkPatternWorkPatterns, DateTime now, CancellationToken cancellationToken)
        {
            TimeSpan lowestStart = TimeSpan.FromHours(24);
            DayOfWeek dayNextNextShift = new DayOfWeek();
            int index = 0;
            for (index = dayIndex + 1; index < 8; index++)
            {
                dayNextNextShift = now.AddDays(index).DayOfWeek;
                var nextNextListWorkPatterns = listWorkPatternWorkPatterns.FindAll(x => x.Day == dayNextNextShift);
                if (nextNextListWorkPatterns.Any())
                {
                    foreach (var part in nextNextListWorkPatterns)
                    {
                        TimeSpan nowTimeOfDay = now.TimeOfDay;
                        TimeSpan start = part.StartTime;
                        TimeSpan end = part.EndTime;

                        if (start < lowestStart)
                        {
                            lowestStart = start;
                        }
                    }
                    break;
                }
            }
            return (lowestStart + TimeSpan.FromDays(index - 1));
        }
        public async Task<bool> CheckIfInsideWorkPatternAsync(WorkPattern workPattern, CancellationToken cancellationToken)
        {
            DateTime today = DateTime.Today.Date;
            DateTime beginWorkPattern = workPattern.StartDate.Date;
            DateTime? endWorkPattern = workPattern.EndDate;
            bool insideWorkPattern = false;

            if (today >= beginWorkPattern & today <= endWorkPattern)
            {
                insideWorkPattern = true;
            }
            else if (today >= beginWorkPattern & endWorkPattern == null)
            {
                insideWorkPattern = true;
            }

            return insideWorkPattern;
        }
        public async Task<List<WorkPatternPart>> CheckAbsentAndOverLapAsync(List<WorkPatternPart> listWorkPatternWorkPatterns, List<Absent> listAbsentPerDay, List<WorkPatternPart> nextListWorkPatterns, int userId, CancellationToken cancellationToken)
        {
            listWorkPatternWorkPatterns = listWorkPatternWorkPatterns.OrderBy(x => x.EndTime).ToList();
            listWorkPatternWorkPatterns = listWorkPatternWorkPatterns.OrderBy(x => x.StartTime).ToList();
            List<WorkPatternPart> newListTodayToAdd = new List<WorkPatternPart>();
            WorkPatternPart previousPart = null;

            if (listAbsentPerDay.Any())
            {
                nextListWorkPatterns = await CheckIfPartSplitAsync(listWorkPatternWorkPatterns, listAbsentPerDay, userId, cancellationToken);
            }

            nextListWorkPatterns = nextListWorkPatterns.OrderBy(x => x.EndTime).ToList();
            nextListWorkPatterns = nextListWorkPatterns.OrderBy(x => x.StartTime).ToList();

            foreach (var part in nextListWorkPatterns)
            {
                (newListTodayToAdd, previousPart) = await OverLapTodayScheduleAsync(part, previousPart, newListTodayToAdd, cancellationToken);
            }

            return newListTodayToAdd;
        }
        public async Task<(List<WorkPatternPart>, WorkPatternPart)> OverLapTodayScheduleAsync(WorkPatternPart part, WorkPatternPart previousPart, List<WorkPatternPart> newListTodayToAdd, CancellationToken cancellationToken)
        {
            var startTime = part.StartTime;
            var endTime = part.EndTime;

            if (!newListTodayToAdd.Any())
            {
                newListTodayToAdd.Add(part);
                previousPart = part;
                return (newListTodayToAdd, previousPart);
            }

            var startPrevious = previousPart.StartTime;
            var endPrevious = previousPart.EndTime;

            newListTodayToAdd = newListTodayToAdd.OrderBy(x => x.StartTime).ToList();
            newListTodayToAdd = newListTodayToAdd.OrderBy(x => x.EndTime).ToList();


            if (startTime <= endPrevious & endTime >= startPrevious & endTime >= endPrevious)
            {
                newListTodayToAdd.Remove(previousPart);
                previousPart.StartTime = startPrevious;
                previousPart.EndTime = endTime;
                newListTodayToAdd.Add(previousPart);
            }
            else if (endTime <= endPrevious)
            {
            }
            else
            {
                newListTodayToAdd.Add(part);
                previousPart = part;
            }

            return (newListTodayToAdd, previousPart);

        }
        public async Task<List<WorkPatternPart>> CheckIfPartSplitAsync(List<WorkPatternPart> listWorkPatternWorkPatterns, List<Absent> listAbsentPerDay, int userId, CancellationToken cancellationToken)
        {
            DateTime today = DateTime.Today.Date;
            var newListWorkPatternWorkPatternsToAdd = new List<WorkPatternPart>();
            var newListWorkPatternWorkPatternsFOR = new List<WorkPatternPart>();
            var finalListWorkPatternWorkPatterns = new List<WorkPatternPart>();

            foreach (var workPatternPart in listWorkPatternWorkPatterns)
            {
                var workPatternPartToAdd = new WorkPatternPart
                {
                    Id = workPatternPart.Id,
                    Day = workPatternPart.Day,
                    StartTime = workPatternPart.StartTime,
                    EndTime = workPatternPart.EndTime,
                };
                newListWorkPatternWorkPatternsToAdd.Add(workPatternPartToAdd);
                newListWorkPatternWorkPatternsFOR.Add(workPatternPartToAdd);

                int indexAbsent = 0;
                finalListWorkPatternWorkPatterns = await BreakWorkPatternAsync(listAbsentPerDay, newListWorkPatternWorkPatternsToAdd, newListWorkPatternWorkPatternsFOR, indexAbsent, cancellationToken);
            }
            return finalListWorkPatternWorkPatterns;
        }
        public async Task<List<WorkPatternPart>> BreakWorkPatternAsync(List<Absent> listAbsentToday, List<WorkPatternPart> listWorkPatternWorkPatternsToAdd, List<WorkPatternPart> listWorkPatternWorkPatternsFOR, int indexAbsent, CancellationToken cancellationToken)
        {
            List<WorkPatternPart> newListWorkPatternPartToAdd = listWorkPatternWorkPatternsToAdd;
            List<WorkPatternPart> newListWorkPatternPartFOR = listWorkPatternWorkPatternsFOR;
            List<WorkPatternPart> finalListWorkPatternWorkPatterns = new List<WorkPatternPart>();

            int numberAbsent = listAbsentToday.Count();
            Absent absent = listAbsentToday[indexAbsent];
            TimeSpan startAbsent = absent.StartDate.TimeOfDay;
            TimeSpan endAbsent = absent.EndDate.TimeOfDay;


            newListWorkPatternPartFOR.Clear();
            foreach (var part in newListWorkPatternPartToAdd)
            {
                newListWorkPatternPartFOR.Add(part);
            }

            foreach (var part in newListWorkPatternPartFOR)
            {
                TimeSpan startPart = part.StartTime;
                TimeSpan endPart = part.EndTime;

                if ((startPart >= startAbsent) & (endPart > endAbsent) & (startPart <= endAbsent) & (endPart >= startAbsent))
                {
                    newListWorkPatternPartToAdd.Remove(part);
                    part.StartTime = endAbsent;
                    newListWorkPatternPartToAdd.Add(part);
                }
                else if ((startPart < startAbsent) & (endPart <= endAbsent) & (startPart <= endAbsent) & (endPart >= startAbsent))
                {
                    newListWorkPatternPartToAdd.Remove(part);
                    part.EndTime = startAbsent;
                    newListWorkPatternPartToAdd.Add(part);
                }
                else if ((startPart < startAbsent) & (endPart > endAbsent))
                {
                    newListWorkPatternPartToAdd.Remove(part);

                    var workPatternsplit1 = new WorkPatternPart
                    {
                        Id = new Guid(),
                        Day = part.Day,
                        StartTime = startPart,
                        EndTime = startAbsent,
                    };

                    var workPatternsplit2 = new WorkPatternPart
                    {
                        Id = new Guid(),
                        Day = part.Day,
                        StartTime = endAbsent,
                        EndTime = endPart,
                    };
                    newListWorkPatternPartToAdd.Add(workPatternsplit1);
                    newListWorkPatternPartToAdd.Add(workPatternsplit2);
                }
                else if ((startPart >= startAbsent) & (startPart <= endAbsent))
                {
                    newListWorkPatternPartToAdd.Remove(part);
                }
            }

            indexAbsent += 1;
            if (indexAbsent < numberAbsent)
            {
                newListWorkPatternPartFOR.Clear();
                foreach (var part in newListWorkPatternPartToAdd)
                {
                    newListWorkPatternPartFOR.Add(part);
                }
                newListWorkPatternPartToAdd = await BreakWorkPatternAsync(listAbsentToday, newListWorkPatternPartToAdd, newListWorkPatternPartFOR, indexAbsent, cancellationToken);
                return newListWorkPatternPartToAdd;
            }
            else
            {
                return newListWorkPatternPartToAdd;
            }
        }
        public void Dispose()
        {
            _cancellationTokenSourceTimers.Cancel();
            _cancellationTokenSourceTimers.Dispose();
        }        
    }
}
