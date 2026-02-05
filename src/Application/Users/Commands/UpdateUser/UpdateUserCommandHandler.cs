using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var targetUser = await _userRepository.GetByIdAsync(request.UserId, ct);
            if (targetUser == null)
                return Result.Failure(UserErrors.NotFound);

            if (targetUser.Email != request.Email.ToLowerInvariant())
            {
                var emailExists = await _userRepository.IsEmailAsync(request.Email, ct);
                if (emailExists)
                    return Result.Failure(UserErrors.EmailExists);
            }

            var admin = await _userRepository.GetByIdAsync(request.AdminId, ct);
            if(admin == null)
                return Result.Failure(UserErrors.AdminNotFound);

            var adminMaxRank = await _roleRepository.GetRankByRoleIdsAsync(admin.RoleIds, ct);
            var targetMaxRank = await _roleRepository.GetRankByRoleIdsAsync(targetUser.RoleIds, ct);

            if (adminMaxRank > targetMaxRank)
                return Result.Failure(UserErrors.HigherRankRequired);


            var newRoles = await _roleRepository.GetManyByIdsAsync(request.RoleIds, ct);
            if (newRoles.Any(r => r.Rank < adminMaxRank))
                return Result.Failure(UserErrors.RoleRankTooHigh);

            targetUser.Update(
                request.FullName,
                request.Email,
                request.RoleIds
            );

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
