using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class StopTimerEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public StopTimerEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }
    }
}
