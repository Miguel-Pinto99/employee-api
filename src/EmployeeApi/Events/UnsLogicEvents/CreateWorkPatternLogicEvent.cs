using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsLogicEvents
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
