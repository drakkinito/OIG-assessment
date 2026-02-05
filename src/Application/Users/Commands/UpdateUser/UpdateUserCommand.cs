using Application.Common.Shared;
using MediatR;

namespace Application.Users.Commands.UpdateUser
{
    public record UpdateUserCommand(Guid UserId, string FullName, string Email, List<Guid> RoleIds, Guid AdminId) 
        : IRequest<Result>;
}
