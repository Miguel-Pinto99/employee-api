using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class DeleteTopicApplicationUserEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public DeleteTopicApplicationUserEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }
    }
}
