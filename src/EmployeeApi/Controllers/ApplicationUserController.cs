using EmployeeApi.Application.ApplicationUsers.Commands.CheckInApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Commands.CheckOutApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Commands.DeleteApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Commands.EditApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Queries.GetAllApplicationUser;
using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Infrastructure;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route(template: "api/v1/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(int id, [FromBody] CreateApplicationUserCommandBody body, CancellationToken cancellationToken)
        {
            var command = new CreateApplicationUserCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);
            return response.ApplicationUser is null ? BadRequest() : Ok(response.ApplicationUser);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> EditAsync(int id, [FromBody] EditApplicationUserCommandBody body, CancellationToken cancellationToken)
        {
            var command = new EditApplicationUserCommand(id, body);
            var response = await _mediator.Send(command, cancellationToken);
            return response.ApplicationUser is null ? NotFound() : Ok(response.ApplicationUser);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllApplicationUserAsync(CancellationToken cancellationToken)
        {
            var command = new GetAllApplicationUserCommand();
            var response = await _mediator.Send(command, cancellationToken);
            return Ok(response.Users);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id, CancellationToken cancellationToken)
        {
            var command = new GetApplicationUserCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.ApplicationUser is null ? NotFound() : Ok(response.ApplicationUser);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteApplicationUserCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.ApplicationUser is null ? NotFound() : Ok(response.ApplicationUser);
        }
        [HttpPost("{id}/check-in")]
        public async Task<IActionResult> CheckInAsync(int id, CancellationToken cancellationToken)
        {
            var command = new CheckInApplicationUserCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.ApplicationUser is null ? NotFound() : Ok(response.ApplicationUser);

        }
        [HttpPost("{id}/check-out")]
        public async Task<IActionResult> CheckOutAsync(int id, CancellationToken cancellationToken)
        {
            var command = new CheckOutApplicationUserCommand(id);
            var response = await _mediator.Send(command, cancellationToken);

            return response.ApplicationUser is null ? NotFound() : Ok(response.ApplicationUser);
        }
    }
}
