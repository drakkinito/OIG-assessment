using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Role.Queries.GetAvailableRoles
{
    public class GetAvailableRolesHandler : IRequestHandler<GetAvailableRolesQuery, Result<List<RoleDto>>>
    {
        private readonly IRoleRepository _roleRepo;
        private readonly IUserRepository _userRepo;

        public GetAvailableRolesHandler(
            IRoleRepository roleRepo,
            IUserRepository userRepo)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
        }

        public async Task<Result<List<RoleDto>>> Handle(GetAvailableRolesQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepo.GetByIdAsync(request.CurrentUserId, cancellationToken);

            if (user == null) 
                return new List<RoleDto>();

            var userRoles = await _roleRepo.GetManyByIdsAsync(user.RoleIds, cancellationToken);
            var currentUserMaxRank = userRoles.Any() ? userRoles.Min(r => r.Rank) : int.MaxValue;

            var roles = await _roleRepo.GetUserRoleByRankAsync(currentUserMaxRank, cancellationToken);

            return  roles
                .Select(r => new RoleDto { Id = r.Id, Name = r.Name, Rank = r.Rank })
                .OrderBy(r => r.Rank)
                .ToList();
        }
    }
}
