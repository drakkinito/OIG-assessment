using Application.Common.Shared;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Organizations.Commands.CreateOrganization
{
    public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, Result<Guid>>
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrganizationCommandHandler(IOrganizationRepository organizationRepository, IUnitOfWork unitOfWork)
        {
            _organizationRepository = organizationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
        {
            Organization organization;

            if (request.ParentId.HasValue)
            {
                var parent = await _organizationRepository.GetByIdAsync(request.ParentId.Value, cancellationToken);
                if (parent == null)
                    return Result<Guid>.Failure(OrganizationErrors.ParentNotFound);

                organization = new Organization(request.Name, parent);
            }
            else
            {
                organization = new Organization(request.Name);
            }

            await _organizationRepository.AddAsync(organization);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(organization.Id);
        }
    }
}
