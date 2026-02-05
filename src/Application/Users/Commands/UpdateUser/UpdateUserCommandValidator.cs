using FluentValidation;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Name cannot be empty.")
                .MinimumLength(3).WithMessage("Name is too short (minimum 3 characters)")
                .MaximumLength(100).WithMessage("The name is too long.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Incorrect Email format");

            RuleFor(x => x.RoleIds)
                .NotEmpty().WithMessage("User must have at least one role")
                .Must(x => x.Count <= 5).WithMessage("You cannot assign more than 5 roles at a time.");

            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.AdminId).NotEmpty();
        }
    }
}
