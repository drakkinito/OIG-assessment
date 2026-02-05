using Application.Common.Shared;
using MediatR;

namespace Application.Users.Commands.CreateUser
{
    public record CreateUserCommand(string FullName, string Email, Guid OrganizationId, List<Guid> SelectedRoleIds, Guid CreatorId) 
        : IRequest<Result<Guid>>;
}
