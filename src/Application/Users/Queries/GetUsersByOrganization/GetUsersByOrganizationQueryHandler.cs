using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Users.Queries.GetUsersByOrganization
{
    public class GetUsersByOrganizationQueryHandler : IRequestHandler<GetUsersByOrganizationQuery, Result<List<UserListItemDto>>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IRoleRepository _roleRepository;

        public GetUsersByOrganizationQueryHandler(
            IUserRepository userRepository,
            IOrganizationRepository organizationRepository, 
            IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _organizationRepository = organizationRepository;
            _roleRepository = roleRepository;
        }

        public async Task<Result<List<UserListItemDto>>> Handle(GetUsersByOrganizationQuery request, CancellationToken ct)
        {
            var organization = await _organizationRepository.GetByIdAsync(request.OrganizationId, ct);
            if (organization == null) 
                return new List<UserListItemDto>();

            var users = await _userRepository.GetUsersByPathAsync(organization.Path, request.SearchTerm, ct);
            var allRoleIds = users.SelectMany(u => u.RoleIds).Distinct().ToList();

            var rolesLookup = await _roleRepository.GetRoleNamesLookupAsync(allRoleIds, ct);

            return users.Select(u => new UserListItemDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                OrganizationName = u.Organization.Name,
                RoleNames = u.RoleIds
                    .Select(id => rolesLookup.GetValueOrDefault(id, "Unknown Role"))
                    .ToList()
            }).ToList();
        }
    }
}
