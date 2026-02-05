using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Organizations.Queries.GetOrganizations.GetOrganizationTree
{
    public class GetOrganizationTreeQueryHandler : IRequestHandler<GetOrganizationTreeQuery, Result<List<OrganizationNodeDto>>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public GetOrganizationTreeQueryHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<Result<List<OrganizationNodeDto>>> Handle(GetOrganizationTreeQuery request, CancellationToken cancellationToken)
        {
            var organizations = await _organizationRepository.GetTreeAsync(request.SearchTerm, cancellationToken);

            var allNodes = organizations.Select(org => new OrganizationNodeDto
            {
                Id = org.Id,
                Name = org.Name,
                ParentId = org.ParentId,
                Children = new List<OrganizationNodeDto>()
            }).ToList();

            return BuildTree(allNodes);
        }

        private List<OrganizationNodeDto> BuildTree(List<OrganizationNodeDto> nodes)
        {
            var nodeDict = nodes.ToDictionary(n => n.Id);
            var rootNodes = new List<OrganizationNodeDto>();

            foreach (var node in nodes)
            {
                if (node.ParentId == null || !nodeDict.ContainsKey(node.ParentId.Value))
                    rootNodes.Add(node);
                else
                    nodeDict[node.ParentId.Value].Children.Add(node);
            }

            return rootNodes;
        }
    }
}
