using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class UpdateTimerEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public UpdateTimerEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }
    }
}
