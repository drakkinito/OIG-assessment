using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Role.Queries.GetAvailableByOrgIdRoles
{
    public class GetAvailableByOrgIdRQueryHandler : IRequestHandler<GetAvailableByOrgIdRQuery, Result<List<RoleDto>>>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IOrganizationRepository _organizationRepository;

        public GetAvailableByOrgIdRQueryHandler(
            IRoleRepository roleRepository,
            IOrganizationRepository organizationRepository)
        {
            _roleRepository = roleRepository;
            _organizationRepository = organizationRepository;
        }

        public async Task<Result<List<RoleDto>>> Handle(GetAvailableByOrgIdRQuery request, CancellationToken ct)
        {
            var organization = await _organizationRepository.GetByIdAsync(request.OrganizationId, ct);
            if (organization == null) 
                return new List<RoleDto>();

            var parts = organization.Path.Split('/');
            var pathsToSearch = new List<string>();
            var currentPath = "";
            foreach (var part in parts)
            {
                currentPath = string.IsNullOrEmpty(currentPath) ? part : $"{currentPath}/{part}";
                pathsToSearch.Add(currentPath);
            }

            var roles = await _roleRepository.GetRolesByPathsAsync(pathsToSearch, ct);

            return roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                Permissions = r.Permissions.ToList()
            }).ToList();
        }
    }
}
