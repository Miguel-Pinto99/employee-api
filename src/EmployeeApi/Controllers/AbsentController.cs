using System.ComponentModel;
using EmployeeApi.Application.Absents.Commands.CreateAbsent;
using EmployeeApi.Application.Absents.Commands.DeleteAbsent;
using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.Absents.Queries.GetAbsent;
using EmployeeApi.Application.Absents.Queries.GetAbsentById;
using EmployeeApi.Application.Absents.Queries.GetAllAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using EmployeeApi.Data;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json;

namespace EmployeeApi.Controllers
{

    [ApiController]
    [Route(template: "api/v1/employee-absent")]

    public class AbsentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AbsentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(int id, [FromBody] CreateAbsentCommandBody body, CancellationToken cancellationToken)
        {
            var command = new CreateAbsentCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);

            return response.Absent is null ? BadRequest() : Ok(response.Absent);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAbsentAsync(CancellationToken cancellationToken)
        {
            var command = new GetAllAbsentCommand();
            var response = await _mediator.Send(command, cancellationToken);
            return Ok(response.ListAbsent);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditAsync(Guid id, [FromBody] EditAbsentCommandBody body, CancellationToken cancellationToken)
        {
            var command = new EditAbsentCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);

            return response.Absent is null ? NotFound() : Ok(response.Absent);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetAsync(Guid id, CancellationToken cancellationToken)
        {
            var command = new GetAbsentCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.Absent is null ? NotFound() : Ok(response.Absent);
        }

        [HttpGet("userId")]
        public async Task<IActionResult> GetByIdAsync(int userId, CancellationToken cancellationToken)
        {
            var command = new GetAbsentByIdCommand(userId);
            var response = await _mediator.Send(command, cancellationToken);

            return Ok(response.ListAbsent);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteAbsentCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.Absent is null ? NotFound() : Ok(response.Absent);
        }
    }
}
