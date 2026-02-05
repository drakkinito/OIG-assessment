using Application.Common.Shared;
using Domain.Interfaces;
using MediatR;

namespace Application.Organizations.Commands.UpdateOrganization
{
    public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, Result>
    {
        private readonly IOrganizationRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOrganizationCommandHandler(IOrganizationRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var organization = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (organization == null)
                return Result.Failure(OrganizationErrors.NotFound);

            if (request.ParentId == organization.Id)
               return Result.Failure(OrganizationErrors.SelfReferencing);

            if (organization.ParentId != request.ParentId)
            {
                string oldPath = organization.Path;

                string newParentPath = "";
                if (request.ParentId.HasValue)
                {
                    var newParent = await _repository.GetByIdAsync(request.ParentId.Value, cancellationToken);
                    if (newParent == null)
                        return Result.Failure(OrganizationErrors.ParentNotFound);

                    newParentPath = newParent.Path;
                }

                organization.UpdateParent(request.ParentId, newParentPath);

                // update descendants (Children, Grandchildren)
                var descendants = await _repository.GetDescendantsAsync(oldPath);
                foreach (var desc in descendants)
                {
                    desc.UpdatePathFromNewParent(oldPath, organization.Path);
                }
            }

            organization.UpdateName(request.Name);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
