using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Users.Queries.GetUsersByOrganization
{
    public record GetUsersByOrganizationQuery(
        Guid OrganizationId,
        string? SearchTerm = null) : IRequest<Result<List<UserListItemDto>>> { }
}
