using Application.Role.Commands.CreateRole;
using FluentValidation;

namespace Application.Role.Commands.UpdateRole
{
    public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(x => x.RoleId).NotEmpty();
            RuleFor(x => x.EditorUserId).NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Role name is required.")
                .MaximumLength(100).WithMessage("The name is too long.");

            RuleFor(x => x.NewRank)
                .GreaterThan(0).WithMessage("The rank must be greater than 0.");

            RuleFor(x => x.NewPermissions)
                .NotNull().WithMessage("The permission list cannot be null.");
        }
    }
}
