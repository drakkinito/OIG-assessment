using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Organizations.Queries.GetOrganizations
{
    public class GetOrganizationsQueryHandler : IRequestHandler<GetOrganizationsQuery, Result<List<OrganizationDto>>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public GetOrganizationsQueryHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<Result<List<OrganizationDto>>> Handle(GetOrganizationsQuery request, CancellationToken cancellationToken)
        {
            var organizations = await _organizationRepository.GetAllAsync(cancellationToken);

            return organizations.Select(org => new OrganizationDto
            {
                Id = org.Id,
                Name = org.Name,
                ParentId = org.ParentId,
                Path = org.Path
            }).ToList();
        }
    }
}
