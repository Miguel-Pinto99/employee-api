using employee_api.Models;
using MediatR;

namespace employee_api.Events.UnsLogicEvents
{
    public class EditApplicationUserLogicEvent : INotification
    {
        public ApplicationUser NewApplicationUser { get; set; }
        public ApplicationUser OldApplicationUser { get; set; }
        public EditApplicationUserLogicEvent(ApplicationUser newApplicationUser, ApplicationUser oldApplicationUser)
        {
            NewApplicationUser = newApplicationUser;
            OldApplicationUser = oldApplicationUser;
        }
    }
}
