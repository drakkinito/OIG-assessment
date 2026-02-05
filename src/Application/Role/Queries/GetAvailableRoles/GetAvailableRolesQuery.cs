using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Role.Queries.GetAvailableRoles
{
    public record GetAvailableRolesQuery(Guid CurrentUserId) : IRequest<Result<List<RoleDto>>>;
}
