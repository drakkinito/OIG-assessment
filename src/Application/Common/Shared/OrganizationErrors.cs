namespace Application.Common.Shared
{
    public static class OrganizationErrors
    {
        public static readonly Error NotFound =
            new("Organization.NotFound", "Organization was not found.");

        public static readonly Error ParentNotFound =
            new("Organization.ParentNotFound", "Parent organization was not found.");

        public static readonly Error HasChildren =
            new("Organization.HasChildren", "It is not possible to delete an organization that has subordinate units.");

        public static readonly Error SelfReferencing =
            new("Organization.SelfReferencing", "An organization cannot be its own father.");
    }
}
