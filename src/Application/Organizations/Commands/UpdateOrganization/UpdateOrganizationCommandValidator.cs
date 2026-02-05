using FluentValidation;

namespace Application.Organizations.Commands.UpdateOrganization
{
    public class UpdateOrganizationCommandValidator : AbstractValidator<UpdateOrganizationCommand>
    {
        public UpdateOrganizationCommandValidator()
        {
            RuleFor(v => v.Id)
                .NotEmpty().WithMessage("Organization Id is required.");

            RuleFor(v => v.Name)
                .NotEmpty().WithMessage("The name cannot be empty..")
                .MaximumLength(200).WithMessage("The name is too long..");

            RuleFor(v => v.ParentId)
                .Must((command, parentId) => parentId != command.Id)
                .WithMessage("An organization cannot be its own father.");
        }
    }
}
