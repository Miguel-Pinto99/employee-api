using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsLogicEvents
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
