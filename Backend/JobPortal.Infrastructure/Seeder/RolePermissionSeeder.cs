using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class RolePermissionSeeder
    {
        public static List<Role> Roles => new()
        {
              new Role { Id = 1, Name = "Admin", DisplayName = "Admin", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Role { Id = 2, Name = "HRManager", DisplayName = "HR Manager", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Role { Id = 3, Name = "HiringManager", DisplayName = "Hiring Manager", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
              new Role { Id = 4, Name = "Interviewer", DisplayName = "Interviewer", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
        };

        public static List<RolePermissionMapping> RolePermission => new()
        {
            //Admin Role
            new RolePermissionMapping { Id = 1, RoleId = 1, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 2, RoleId = 1, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 3, RoleId = 1, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 4, RoleId = 1, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 5, RoleId = 1, PermissionId = 5, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 6, RoleId = 1, PermissionId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 7, RoleId = 1, PermissionId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 8, RoleId = 1, PermissionId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 9, RoleId = 1, PermissionId = 9, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 10, RoleId = 1, PermissionId = 10, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 11, RoleId = 1, PermissionId = 11, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 12, RoleId = 1, PermissionId = 12, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 13, RoleId = 1, PermissionId = 13, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 14, RoleId = 1, PermissionId = 14, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 15, RoleId = 1, PermissionId = 15, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 16, RoleId = 1, PermissionId = 16, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 17, RoleId = 1, PermissionId = 17, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 18, RoleId = 1, PermissionId = 18, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 19, RoleId = 1, PermissionId = 19, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 20, RoleId = 1, PermissionId = 20, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 21, RoleId = 1, PermissionId = 21, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 22, RoleId = 1, PermissionId = 22, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 23, RoleId = 1, PermissionId = 23, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 24, RoleId = 1, PermissionId = 24, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 25, RoleId = 1, PermissionId = 25, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 26, RoleId = 1, PermissionId = 26, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 27, RoleId = 1, PermissionId = 27, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 28, RoleId = 1, PermissionId = 28, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 29, RoleId = 1, PermissionId = 29, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 30, RoleId = 1, PermissionId = 30, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 31, RoleId = 1, PermissionId = 31, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 32, RoleId = 1, PermissionId = 32, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 33, RoleId = 1, PermissionId = 33, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 34, RoleId = 1, PermissionId = 34, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 35, RoleId = 1, PermissionId = 35, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 36, RoleId = 1, PermissionId = 36, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 37, RoleId = 1, PermissionId = 37, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 38, RoleId = 1, PermissionId = 38, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 39, RoleId = 1, PermissionId = 39, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 40, RoleId = 1, PermissionId = 40, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 41, RoleId = 1, PermissionId = 41, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 42, RoleId = 1, PermissionId = 42, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 43, RoleId = 1, PermissionId = 43, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 44, RoleId = 1, PermissionId = 44, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 45, RoleId = 1, PermissionId = 45, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 46, RoleId = 1, PermissionId = 46, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },

            //HR Manager Role
            new RolePermissionMapping { Id = 47, RoleId = 2, PermissionId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 48, RoleId = 2, PermissionId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 49, RoleId = 2, PermissionId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 50, RoleId = 2, PermissionId = 9, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 51, RoleId = 2, PermissionId = 11, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 52, RoleId = 2, PermissionId = 12, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 53, RoleId = 2, PermissionId = 13, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 54, RoleId = 2, PermissionId = 14, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 55, RoleId = 2, PermissionId = 15, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 56, RoleId = 2, PermissionId = 16, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 57, RoleId = 2, PermissionId = 17, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 58, RoleId = 2, PermissionId = 19, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 59, RoleId = 2, PermissionId = 20, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 60, RoleId = 2, PermissionId = 21, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 61, RoleId = 2, PermissionId = 22, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 62, RoleId = 2, PermissionId = 23, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 63, RoleId = 2, PermissionId = 24, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 64, RoleId = 2, PermissionId = 25, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 65, RoleId = 2, PermissionId = 26, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 66, RoleId = 2, PermissionId = 28, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 67, RoleId = 2, PermissionId = 29, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 68, RoleId = 2, PermissionId = 31, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 69, RoleId = 2, PermissionId = 41, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 70, RoleId = 2, PermissionId = 42, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 71, RoleId = 2, PermissionId = 43, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            
            //Hiring Manager Role
            new RolePermissionMapping { Id = 72, RoleId = 3, PermissionId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 73, RoleId = 3, PermissionId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 74, RoleId = 3, PermissionId = 12, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 75, RoleId = 3, PermissionId = 13, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 76, RoleId = 3, PermissionId = 41, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 77, RoleId = 3, PermissionId = 42, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            
            //Changed Permissions For Role ID 2
            new RolePermissionMapping { Id = 78, RoleId = 2, PermissionId = 44, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            
            //Interview Role
            new RolePermissionMapping { Id = 79, RoleId = 4, PermissionId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 80, RoleId = 4, PermissionId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 81, RoleId = 4, PermissionId = 25, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 82, RoleId = 4, PermissionId = 26, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 83, RoleId = 4, PermissionId = 27, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 84, RoleId = 4, PermissionId = 41, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 85, RoleId = 4, PermissionId = 42, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
        
            //Hiring Manager & Interviewer Resume & Cover letter Permissions
            new RolePermissionMapping { Id = 86, RoleId = 3, PermissionId = 20, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 87, RoleId = 3, PermissionId = 21, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 88, RoleId = 4, PermissionId = 20, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 89, RoleId = 4, PermissionId = 21, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 90, RoleId = 3, PermissionId = 23, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 91, RoleId = 3, PermissionId = 24, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 92, RoleId = 4, PermissionId = 23, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 93, RoleId = 4, PermissionId = 24, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
        };

        public static List<RolePermissionMapping> OtherRolePermission => new()
        {
            new RolePermissionMapping { Id = 94, RoleId = 1, PermissionId = 47, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 95, RoleId = 3, PermissionId = 47, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 96, RoleId = 1, PermissionId = 48, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
            new RolePermissionMapping { Id = 97, RoleId = 2, PermissionId = 48, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
        };

        public static void SeedRolePermissionMappings(ModelBuilder modelBuilder)
        {

            //Roles list 
            modelBuilder.Entity<Role>().HasData(Roles);

            //Roles Permissions Mappings list
            modelBuilder.Entity<RolePermissionMapping>().HasData(RolePermission);
            modelBuilder.Entity<RolePermissionMapping>().HasData(OtherRolePermission);
        }
    }
}
