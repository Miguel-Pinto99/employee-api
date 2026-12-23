using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class PublishCheckInEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public PublishCheckInEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }

    }
}
