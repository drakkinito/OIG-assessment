namespace Application.Common.Shared
{
    public static class UserErrors
    {
        public static readonly Error NotFound =
            new("User.NotFound", "User was not found.");

        public static readonly Error CreatorNotFound =
            new("User.CreatorNotFound", "Creator was not found.");

        public static readonly Error AdminNotFound =
            new("User.AdminNotFound", "Admin was not found.");

        public static readonly Error HigherRankRequired =
            new("User.HigherRankRequired", "You cannot edit a user with a higher rank.");

        public static readonly Error RoleRankTooHigh =
            new("User.RoleRankTooHigh", "You cannot assign roles higher than your own rank.");

        public static readonly Error EmailExists =
            new("User.EmailExists", "This email is already taken by another user.");

        public static readonly Error AccessDenied =
            new("User.AccessDenied", "You cannot create users for other organizations.");

        public static readonly Error InsufficientRoleRights =
            new("User.InsufficientRoleRights", "Insufficient rights to assign this role.");
    }
}
