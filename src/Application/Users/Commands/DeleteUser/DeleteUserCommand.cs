using Application.Common.Shared;
using MediatR;

namespace Application.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(Guid UserId, Guid AdminId) : IRequest<Result>;
}
