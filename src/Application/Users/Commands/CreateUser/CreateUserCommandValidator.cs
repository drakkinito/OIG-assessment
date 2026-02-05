using FluentValidation;

namespace Application.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required")
                .MaximumLength(100).WithMessage("Last name is too long");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("F");

            RuleFor(x => x.OrganizationId)
                .NotEmpty().WithMessage("OrganizationId is required");

            RuleFor(x => x.SelectedRoleIds)
                .NotEmpty().WithMessage("User must be assigned to a role");
        }
    }
}
