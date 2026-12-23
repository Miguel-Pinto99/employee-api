using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class PublishWorkPatternEvent : INotification
    {
        public ApplicationUser ApplicationUser { get; set; }
        public PublishWorkPatternEvent(ApplicationUser applicationUser)
        {
            ApplicationUser = applicationUser;
        }
    }
}
