using JobPortal.Domain.Entities.Menus;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class MenuSeeder
    {
        public static void SeedMenus(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Menu>().HasData(
              new Menu { Id = 1, Title = "Dashboard", Route = "/dashboard", Icon = "Home", SortOrder = 10, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 2, Title = "Master Codes", Route = "/mastercodes", Icon = "Groups", SortOrder = 20, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 3, Title = "Roles", Route = "/roles", Icon = "ManageAccounts", SortOrder = 30, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 4, Title = "Users", Route = "/users", Icon = "Groups", SortOrder = 40, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 5, Title = "Jobs", Route = "/jobs", Icon = "Work", CreatedBy = 1, SortOrder = 50, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 6, Title = "Applicants", Route = "/applicants", Icon = "Person", SortOrder = 60, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 7, Title = "Applicants Evaluations", Route = "/applicantevaluations", Icon = "TransferWithinAStation", SortOrder = 70, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 8, Title = "Interviews", Route = "/interviews", Icon = "ScheduleSend", SortOrder = 80, IsUniversal = false, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Menu { Id = 9, Title = "Logout", Route = "/logout", Icon = "Logout", SortOrder = 9999, IsUniversal = true, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            modelBuilder.Entity<RoleMenuMapping>().HasData(
              new RoleMenuMapping { Id = 1, RoleId = 1, MenuId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 2, RoleId = 1, MenuId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 3, RoleId = 1, MenuId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 4, RoleId = 1, MenuId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 5, RoleId = 1, MenuId = 5, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 6, RoleId = 2, MenuId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 7, RoleId = 2, MenuId = 5, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 8, RoleId = 2, MenuId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 9, RoleId = 2, MenuId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 10, RoleId = 3, MenuId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 11, RoleId = 3, MenuId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 12, RoleId = 3, MenuId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 13, RoleId = 3, MenuId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 14, RoleId = 4, MenuId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
              new RoleMenuMapping { Id = 15, RoleId = 4, MenuId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );
        }
    }
}
