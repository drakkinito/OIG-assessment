using Application.Organizations.Commands.CreateOrganization;
using Application.Organizations.Queries.GetOrganizations;
using Application.DTOs;
using MediatR;
using Application.Organizations.Commands.UpdateOrganization;
using Microsoft.AspNetCore.Mvc;
using Application.Organizations.Commands.DeleteOrganization;
using Application.Organizations.Queries.GetOrganizations.GetOrganizationTree;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationsController : ApiController
    {
        private readonly IMediator _mediator;

        public OrganizationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetOrganizationsQuery(), ct));
        }

        [HttpGet("tree")]
        public async Task<IActionResult> GetTree([FromQuery] string? searchTerm, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new GetOrganizationTreeQuery { SearchTerm = searchTerm }, ct));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrganizationCommand command, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(command, ct));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateOrganizationCommand command, CancellationToken ct)
        {
            if (id != command.Id) 
                return BadRequest("ID mismatch");

            return HandleResult(await _mediator.Send(command, ct));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            return HandleResult(await _mediator.Send(new DeleteOrganizationCommand(id)));
        }
    }
}
