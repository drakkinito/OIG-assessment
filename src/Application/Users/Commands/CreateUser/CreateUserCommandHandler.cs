using Application.Common.Shared;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken ct)
        {
            var creator = await _userRepository.GetByIdAsync(request.CreatorId, ct);
            if(creator == null)
                return Result<Guid>.Failure(UserErrors.CreatorNotFound);

            bool isEmailUnique = await _userRepository.IsEmailUniqueAsync(request.Email, ct);
            if(!isEmailUnique)
                return Result<Guid>.Failure(UserErrors.EmailExists);

            var creatorMaxRank = await _roleRepository.GetRankByRoleIdsAsync(creator.RoleIds, ct);
            if (creatorMaxRank > 1 && creator.OrganizationId != request.OrganizationId)
                return Result<Guid>.Failure(UserErrors.AccessDenied);

            var targetRoles = await _roleRepository.GetManyByIdsAsync(request.SelectedRoleIds, ct);
            if (targetRoles.Any(r => r.Rank < creatorMaxRank))
                return Result<Guid>.Failure(UserErrors.InsufficientRoleRights);

            var newUser = new User(
                request.FullName,
                request.Email,
                request.OrganizationId,
                request.SelectedRoleIds
            );

            await _userRepository.AddAsync(newUser, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(newUser.Id);
        }
    }
}