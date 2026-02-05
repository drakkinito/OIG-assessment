using Application.Users.Commands.CreateUser;
using Application.Users.Commands.DeleteUser;
using Application.Users.Commands.UpdateUser;
using Application.Users.Queries.GetUser;
using Application.Users.Queries.GetUsersByOrganization;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ApiController
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] Guid organizationId, [FromQuery] string? searchTerm, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetUsersByOrganizationQuery(organizationId, searchTerm), ct));

        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetUserByIdQuery(id), ct));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(command, ct));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserCommand request, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new UpdateUserCommand(
                id,
                request.FullName,
                request.Email,
                request.RoleIds,
                request.AdminId), ct));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, [FromQuery] Guid adminId, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new DeleteUserCommand(id, adminId), ct));
        }
    }
}
