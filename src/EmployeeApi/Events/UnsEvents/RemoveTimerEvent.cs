using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class RemoveTimerEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public RemoveTimerEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }
    }
}
