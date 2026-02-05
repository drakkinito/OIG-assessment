using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Role.Commands.CreateRole
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRoleCommandHandler(
            IRoleRepository roleRepository, 
            IUserRepository userRepository, 
            IUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken ct)
        {
            var targetRole = await _roleRepository.GetByIdAsync(request.RoleId, ct);
            if (targetRole == null)
                return Result.Failure(RoleErrors.NotFound);

            var editor = await _userRepository.GetByIdAsync(request.EditorUserId, ct);
            if(editor == null)
                return Result.Failure(RoleErrors.EditorNotFound);

            var editorRoles = await _roleRepository.GetManyByIdsAsync(editor.RoleIds, ct);
            if (!editorRoles.Any())
                return Result.Failure(RoleErrors.NoRolesAssigned);

            var bestEditorRole = editorRoles.OrderBy(r => r.Rank).First();
            if (bestEditorRole.Rank >= targetRole.Rank)
                return Result.Failure(RoleErrors.InsufficientRankToEdit(bestEditorRole.Rank, targetRole.Rank));

            if (bestEditorRole.Rank >= request.NewRank)
               return Result.Failure(RoleErrors.CannotAssignHigherRank(request.NewRank, bestEditorRole.Rank));

            targetRole.UpdateDetails(request.Name, request.NewRank, request.NewPermissions);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
