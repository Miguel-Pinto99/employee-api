using employee_api.Models;
using MediatR;

namespace employee_api.Events.UnsEvents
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
