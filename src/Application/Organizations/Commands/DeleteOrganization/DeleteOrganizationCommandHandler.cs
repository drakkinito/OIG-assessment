using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Organizations.Commands.DeleteOrganization
{
    public class DeleteOrganizationCommandHandler : IRequestHandler<DeleteOrganizationCommand, Result>
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteOrganizationCommandHandler(IOrganizationRepository organizationRepository, IUnitOfWork unitOfWork)
        {
            _organizationRepository = organizationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
        {
            var organization = await _organizationRepository.GetByIdAsync(request.Id, cancellationToken);
            if (organization == null)
                return Result.Failure(OrganizationErrors.NotFound);

            var hasChildren = await _organizationRepository.HasChildrenAsync(organization.Id);
            if (hasChildren)
                return Result.Failure(OrganizationErrors.HasChildren);

            _organizationRepository.Remove(organization);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
