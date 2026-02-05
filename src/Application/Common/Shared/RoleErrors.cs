namespace Application.Common.Shared
{
    public static class RoleErrors
    {
        public static readonly Error NotFound =
            new("Role.NotFound", "Role was not found.");

        public static readonly Error EditorNotFound =
            new("Role.EditorNotFound", "Editor was not found.");

        public static readonly Error NoRolesAssigned =
            new("Role.NoRolesAssigned", "The editor has no assigned roles.");

        public static Error InsufficientRankToEdit(int editorRank, int targetRank) => new(
          "Role.InsufficientRankToEdit",
          $"Your rank ({editorRank}) is insufficient to edit a role with rank {targetRank}.");

        public static Error CannotAssignHigherRank(int requestedRank, int editorRank) => new(
            "Role.CannotAssignHigherRank",
            $"You cannot set rank {requestedRank} because your highest rank is {editorRank}.");

        public static Error InsufficientPermissions = 
            new("Role.InsufficientPermissions", "The editor does not have any role to perform this action");
        
    }
}
