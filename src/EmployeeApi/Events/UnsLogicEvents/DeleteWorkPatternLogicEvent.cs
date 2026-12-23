using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsLogicEvents
{
    public class DeleteWorkPatternLogicEvent : INotification
    {
        public WorkPattern WorkPattern { get; set; }
        public DeleteWorkPatternLogicEvent(WorkPattern workPattern)
        {
            WorkPattern = workPattern;
        }
    }
}
