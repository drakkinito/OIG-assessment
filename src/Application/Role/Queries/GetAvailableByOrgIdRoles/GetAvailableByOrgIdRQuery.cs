using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Role.Queries.GetAvailableByOrgIdRoles
{
    public record GetAvailableByOrgIdRQuery(Guid OrganizationId) : IRequest<Result<List<RoleDto>>>;
}
