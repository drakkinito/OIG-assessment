using Application.DTOs;
using Application.Role.Commands.CreateRole;
using Application.Role.Queries.GetAvailableByOrgIdRoles;
using Application.Role.Queries.GetAvailableRoles;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ApiController
    {
        private readonly IMediator _mediator;
        public RolesController(IMediator mediator) => _mediator = mediator;


        [HttpGet("available/{organizationId}")]
        public async Task<IActionResult> GetAvailable(Guid organizationId, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetAvailableByOrgIdRQuery(organizationId), ct));
        }

        [HttpGet("available")]
        [ProducesResponseType(typeof(List<RoleDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableRoles([FromQuery] Guid currentUserId, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetAvailableRolesQuery(currentUserId), ct));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleCommand command, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(command, ct));
        }
    }
}
