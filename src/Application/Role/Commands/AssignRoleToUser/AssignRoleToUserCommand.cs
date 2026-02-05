using Application.Common.Shared;
using MediatR;
namespace Application.Role.Commands.AssignRoleToUser
{
    public record AssignRoleToUserCommand(Guid UserId, Guid RoleId,Guid EditorUserId) : IRequest<Result>;
}
