using Domain.Interfaces;
using FluentValidation;

namespace Application.Organizations.Commands.CreateOrganization
{
    public class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
    {
        public CreateOrganizationCommandValidator(IOrganizationRepository repository)
        {
            RuleFor(v => v.Name)
                .NotEmpty().WithMessage("Organization name is required.")
                .MaximumLength(200).WithMessage("The name cannot exceed 200 characters.");

            RuleFor(v => v.ParentId)
                .NotEqual(Guid.Empty).When(v => v.ParentId.HasValue)
                .WithMessage("ParentId cannot be empty.");
        }
    }
}
