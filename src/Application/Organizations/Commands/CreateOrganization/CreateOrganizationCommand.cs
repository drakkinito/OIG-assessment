using Application.Common.Shared;
using MediatR;

namespace Application.Organizations.Commands.CreateOrganization
{
    public record CreateOrganizationCommand(string Name, Guid? ParentId) : IRequest<Result<Guid>>;
}
