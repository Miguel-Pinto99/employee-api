using System;
using System.Threading;
using System.Threading.Tasks;
using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Data;
using EmployeeApi.Events;
using EmployeeApi.Events.AbsentLogicEvents;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Application.Absents.Commands.EditAbsent
{
    public class EditAbsentHandler : IRequestHandler<EditAbsentCommand, EditAbsentResponse>
    {
        private readonly IAbsentRepository _repository;
        private readonly IMediator _mediator;

        public EditAbsentHandler(IAbsentRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<EditAbsentResponse> Handle(EditAbsentCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var absent = new Models.Absent
            {
                Id = command.Id,
                StartDate = command.Body.StartDate,
                EndDate = command.Body.EndDate,
                Description = command.Body?.Description,
            };

            var updatedAbsent = await _repository.UpdateAbsentAsync(absent, cancellationToken);
            if (updatedAbsent != null)
            {
                await _mediator.Publish(new AbsentLogicEvent(updatedAbsent), cancellationToken);
            }


            return new EditAbsentResponse
            {
                Absent = updatedAbsent
            };
        }
    }
}
