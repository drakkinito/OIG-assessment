using FluentValidation;

namespace Application.Organizations.Commands.DeleteOrganization
{
    public class DeleteOrganizationCommandValidator : AbstractValidator<DeleteOrganizationCommand>
    {
        public DeleteOrganizationCommandValidator() {
            RuleFor(v => v.Id)
                .NotEmpty().WithMessage("The ID to delete is required");
        }
    }
}
