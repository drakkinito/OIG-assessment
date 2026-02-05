using Application.Common.Shared;
using MediatR;

namespace Application.Organizations.Commands.UpdateOrganization
{
    public record UpdateOrganizationCommand(Guid Id, string Name, Guid? ParentId) : IRequest<Result>;
}
