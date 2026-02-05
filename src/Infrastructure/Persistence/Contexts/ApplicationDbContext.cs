using Application.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {
        }

        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            var rootOrgId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var childOrgId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            var adminRoleId = Guid.Parse("A1111111-1111-1111-1111-111111111111");
            var managerRoleId = Guid.Parse("B2222222-2222-2222-2222-222222222222");
            var userRoleId = Guid.Parse("C3333333-3333-3333-3333-333333333333");

            var adminUserId = Guid.Parse("00000000-0000-0000-0000-AAAAAAAAAAAA");
            var managerUserId = Guid.Parse("00000000-0000-0000-0000-BBBBBBBBBBBB");
            var empUserId = Guid.Parse("00000000-0000-0000-0000-CCCCCCCCCCCC");

            modelBuilder.Entity<Organization>().HasData(
                new
                {
                    Id = rootOrgId,
                    Name = "Main Headquarters",
                    Path = $"{rootOrgId}/",
                    ParentId = (Guid?)null
                },
                new
                {
                    Id = childOrgId,
                    Name = "IT Branch",
                    Path = $"{rootOrgId}/{childOrgId}/",
                    ParentId = rootOrgId
                }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role(
                    adminRoleId, 
                    PredefinedRoles.AdminName, 
                    1, 
                    new[] { AppPermissions.RolesManage, AppPermissions.UsersEdit }),
                new Role(
                    managerRoleId, 
                    PredefinedRoles.ManagerName,
                    10, 
                    new[] { AppPermissions.UsersView, AppPermissions.UsersEdit }),
                new Role(
                    userRoleId,
                    PredefinedRoles.EmployeeName,
                    100, 
                    new[] { AppPermissions.ProfileView, AppPermissions.ProfileEdit })
            );

            var admin = new
            {
                Id = adminUserId,
                FullName = "System Administrator",
                Email = "admin@system.com",
                IsDeleted = false,
                OrganizationId = rootOrgId,
                RoleIds = new List<Guid> { adminRoleId }
            };
            var manager = new
            {
                Id = managerUserId,
                FullName = "Branch Manager",
                Email = "manager@branch.com",
                IsDeleted = false,
                OrganizationId = childOrgId,
                RoleIds = new List<Guid> { managerRoleId, userRoleId }
            };
            var emp = new
            {
                Id = empUserId,
                FullName = "Empoyee",
                Email = "emp@branch.com",
                IsDeleted = false,
                OrganizationId = childOrgId,
                RoleIds = new List<Guid> { managerRoleId, userRoleId }
            };
            modelBuilder.Entity<User>().HasData(admin, manager, emp);

            base.OnModelCreating(modelBuilder);
        }
    }
}
