using employee_api.Models;
using MediatR;

namespace employee_api.Events.UnsLogicEvents
{
    public class CreateWorkPatternLogicEvent : INotification
    {
        public WorkPattern WorkPattern { get; set; }
        public CreateWorkPatternLogicEvent(WorkPattern workPattern)
        {
            WorkPattern = workPattern;
        }
    }
}
