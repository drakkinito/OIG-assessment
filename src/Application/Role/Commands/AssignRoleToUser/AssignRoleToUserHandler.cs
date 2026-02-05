using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Role.Commands.AssignRoleToUser
{
    public class AssignRoleToUserHandler : IRequestHandler<AssignRoleToUserCommand, Result>
    {
        private readonly IUserRepository _userRepo;
        private readonly IRoleRepository _roleRepo;
        private readonly IUnitOfWork _unitOfWork;

        public AssignRoleToUserHandler(
            IUserRepository userRepo,
            IRoleRepository roleRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(AssignRoleToUserCommand request, CancellationToken ct)
        {
            var targetUser = await _userRepo.GetByIdAsync(request.UserId, ct);
            if (targetUser == null)
                return Result.Failure(RoleErrors.NotFound);

            var editor = await _userRepo.GetByIdAsync(request.EditorUserId, ct);
            if (editor == null)
                return Result.Failure(RoleErrors.EditorNotFound);

            var roleToAssign = await _roleRepo.GetByIdAsync(request.RoleId, ct);
            if(roleToAssign == null)
                return Result.Failure(RoleErrors.NotFound);

            var editorRoles = await _roleRepo.GetManyByIdsAsync(editor.RoleIds, ct);

            if (!editorRoles.Any())
                return Result.Failure(RoleErrors.InsufficientPermissions);

            var bestEditorRole = editorRoles.OrderBy(r => r.Rank).First();
            targetUser.AssignRole(roleToAssign, bestEditorRole);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
