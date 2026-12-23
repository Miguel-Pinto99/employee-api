using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Application.ApplicationUsers.Queries.GetLocation
{
    public class GetLocationHandler : IRequestHandler<GetLocationCommand, GetLocationResponse>
    {
        private readonly IApplicationUsersRepository _repository;

        public GetLocationHandler(IApplicationUsersRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetLocationResponse> Handle(GetLocationCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            string officeLocation = command.OfficeLocation;
            UsersEachLocation usersEachLocation = await _repository.GetLocationAsync(officeLocation, cancellationToken);

            return new GetLocationResponse
            {
                UserEachLocation = usersEachLocation
            };
        }
    }
}
