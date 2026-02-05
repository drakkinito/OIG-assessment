using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Organizations.Queries.GetOrganizations
{
    public record GetOrganizationsQuery : IRequest<Result<List<OrganizationDto>>>;
}
