using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Organizations.Queries.GetOrganizations.GetOrganizationTree
{
    public record GetOrganizationTreeQuery : IRequest<Result<List<OrganizationNodeDto>>> {
        public string? SearchTerm { get; set; }
    };
}
