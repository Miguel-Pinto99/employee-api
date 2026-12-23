using employee_api.Models;
using MediatR;

namespace employee_api.Events.UnsLogicEvents
{
    public class EditWorkPatternLogicEvent : INotification
    {
        public WorkPattern WorkPattern { get; set; }
        public EditWorkPatternLogicEvent(WorkPattern workPattern)
        {
            WorkPattern = workPattern;
        }
    }
}
