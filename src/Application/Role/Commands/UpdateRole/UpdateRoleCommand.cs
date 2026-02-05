using Application.Common.Shared;
using MediatR;

namespace Application.Role.Commands.CreateRole
{
    public record UpdateRoleCommand : IRequest<Result>
    {
        public Guid RoleId { get; init; }
        public string Name { get; init; }
        public int NewRank { get; init; }
        public List<string> NewPermissions { get; init; }
        public Guid EditorUserId { get; init; }
    }
}
