using Application.Common.Shared;
using Application.DTOs;
using MediatR;

namespace Application.Users.Queries.GetUser
{
    public record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDetailsDto>>;
}
