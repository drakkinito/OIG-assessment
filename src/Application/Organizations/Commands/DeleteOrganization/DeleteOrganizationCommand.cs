using Application.Common.Shared;
using MediatR;

namespace Application.Organizations.Commands.DeleteOrganization
{
    public record DeleteOrganizationCommand(Guid Id) : IRequest<Result>;
}
