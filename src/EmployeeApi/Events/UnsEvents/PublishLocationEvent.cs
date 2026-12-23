using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Events.UnsEvents
{
    public class PublishLocationEvent : INotification
    {
        public UsersEachLocation UsersEachLocation { get; set; }
        public string OfficeLocation { get; set; }
        public PublishLocationEvent(UsersEachLocation usersEachLocation, string officeLocation)
        {
            UsersEachLocation = usersEachLocation;
            OfficeLocation = officeLocation;
        }
    }
}
