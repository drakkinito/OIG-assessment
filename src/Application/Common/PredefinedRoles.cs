namespace Application.Common
{
    public static class PredefinedRoles
    {
        public static readonly Guid AdminId = Guid.Parse("A1111111-1111-1111-1111-111111111111");
        public static readonly Guid ManagerId = Guid.Parse("B2222222-2222-2222-2222-222222222222");
        public static readonly Guid EmployeeId = Guid.Parse("C3333333-3333-3333-3333-333333333333");

        public const string AdminName = "SuperAdmin";
        public const string ManagerName = "OrganizationManager";
        public const string EmployeeName = "Employee";

        public const int AdminRank = 1;
        public const int ManagerRank = 10;
        public const int EmployeeRank = 100;
    }
}
