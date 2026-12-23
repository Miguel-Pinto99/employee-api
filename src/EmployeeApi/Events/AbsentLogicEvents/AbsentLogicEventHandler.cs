using EmployeeApi.Events.AbsentLogicEvents;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.AbsentLogicEvents
{
    public class AbsentLogicEvent : INotification
    {
        public Absent Absent { get; set; }
        public AbsentLogicEvent(Absent absent)
        {
            Absent = absent;
        }
    }
}
