using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Users.Commands.DeleteUser
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserHandler(IUserRepository userRepository, IRoleRepository roleRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, ct);
            if(user == null)
                return Result.Failure(UserErrors.NotFound);

            var admin = await _userRepository.GetByIdAsync(request.AdminId, ct);
            if (admin == null)
                return Result.Failure(UserErrors.AdminNotFound);

            var adminMaxRank = await _roleRepository.GetRankByRoleIdsAsync(admin.RoleIds, ct);
            var targetMaxRank = await _roleRepository.GetRankByRoleIdsAsync(user.RoleIds, ct);
           
            if (adminMaxRank > targetMaxRank)
                return Result.Failure(UserErrors.HigherRankRequired);

            user.Delete();

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
