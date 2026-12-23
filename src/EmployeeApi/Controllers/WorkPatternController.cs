using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.WorkPatterns.Commands.CreateWorkPattern;
using EmployeeApi.Application.WorkPatterns.Commands.DeleteWorkPattern;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using EmployeeApi.Application.WorkPatterns.Queries.GetAllWorkPattern;
using EmployeeApi.Application.WorkPatterns.Queries.GetWorkPattern;
using EmployeeApi.Data;
using EmployeeApi.Infrastructure;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route(template: "api/v1/work-patterns")]
    public class WorkPatternController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkPatternController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(int id, [FromBody] CreateWorkPatternCommandBody body, CancellationToken cancellationToken)
        {

            var command = new CreateWorkPatternCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);

            return response.WorkPattern is null ? BadRequest() : Ok(response.WorkPattern);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWorkPatternsAsync(CancellationToken cancellationToken)
        {
            var command = new GetAllWorkPatternCommand();
            var response = await _mediator.Send(command, cancellationToken);
            return Ok(response.WorkPatterns);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditAsync(Guid id, [FromBody] EditWorkPatternCommandBody body, CancellationToken cancellationToken)
        {
            var command = new EditWorkPatternCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);

            return response.WorkPattern is null ? NotFound() : Ok(response.WorkPattern);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetAsync(Guid id, CancellationToken cancellationToken)
        {
            var command = new GetWorkPatternCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.WorkPattern is null ? NotFound() : Ok(response.WorkPattern);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteWorkPatternCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.WorkPattern is null ? NotFound() : Ok(response.WorkPattern);
        }
    }
}
