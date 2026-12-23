using System.Diagnostics;
using System.Net.NetworkInformation;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


namespace EmployeeApi.Application.EventHandlers.UnsEventHandlers
{
    public class PublishLocationEventHandler : INotificationHandler<PublishLocationEvent>
    {

        private readonly IUnsService _unsService;

        public PublishLocationEventHandler(IUnsService unsService)
        {
            _unsService = unsService;
        }

        public async Task Handle(PublishLocationEvent notification, CancellationToken cancellationToken)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            UsersEachLocation usersEachLocation = notification.UsersEachLocation;
            string officeLocation = notification.OfficeLocation;


            await _unsService.PublishLocationAsync(usersEachLocation, officeLocation, cancellationToken);
        }


    }
}
