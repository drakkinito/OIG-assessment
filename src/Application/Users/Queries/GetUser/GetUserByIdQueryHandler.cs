
using Application.Common.Shared;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Users.Queries.GetUser
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailsDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public GetUserByIdQueryHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository) {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        } 

        public async Task<Result<UserDetailsDto>> Handle(GetUserByIdQuery request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<UserDetailsDto>.Failure(UserErrors.NotFound);

            var roles = await _roleRepository.GetManyByIdsAsync(user.RoleIds, ct);
            var roleNames = roles.Select(r => r.Name).ToList();

            return new UserDetailsDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                OrganizationId = user.OrganizationId,
                RoleIds = user.RoleIds.ToList(),
                RoleNames = roleNames
            };
        }
    }
}
