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

        public static void SeedRolePermissionMappings(ModelBuilder modelBuilder)
        {

            //Roles list added
            modelBuilder.Entity<Role>().HasData(Roles);

            //User RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                  new RolePermissionMapping { Id = 1, RoleId = 1, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 2, RoleId = 1, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 3, RoleId = 1, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 4, RoleId = 1, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 5, RoleId = 1, PermissionId = 5, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Job RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                  new RolePermissionMapping { Id = 6, RoleId = 2, PermissionId = 6, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 7, RoleId = 2, PermissionId = 7, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 8, RoleId = 2, PermissionId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 9, RoleId = 2, PermissionId = 9, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 10, RoleId = 2, PermissionId = 10, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                  new RolePermissionMapping { Id = 11, RoleId = 3, PermissionId = 11, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Resume and CoverLetter RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 12, RoleId = 3, PermissionId = 12, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 13, RoleId = 3, PermissionId = 13, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 14, RoleId = 3, PermissionId = 14, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 15, RoleId = 3, PermissionId = 15, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 16, RoleId = 3, PermissionId = 16, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 17, RoleId = 3, PermissionId = 17, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 18, RoleId = 3, PermissionId = 18, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Applicant RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 19, RoleId = 3, PermissionId = 19, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 20, RoleId = 3, PermissionId = 20, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 21, RoleId = 3, PermissionId = 21, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 22, RoleId = 3, PermissionId = 22, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 23, RoleId = 3, PermissionId = 23, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 24, RoleId = 3, PermissionId = 24, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );
      
            //Interview Schedule RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 25, RoleId = 3, PermissionId = 25, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 26, RoleId = 3, PermissionId = 26, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 27, RoleId = 3, PermissionId = 27, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 28, RoleId = 3, PermissionId = 28, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 29, RoleId = 3, PermissionId = 29, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 30, RoleId = 3, PermissionId = 30, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Report RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 31, RoleId = 3, PermissionId = 31, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //MasterCode RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 32, RoleId = 1, PermissionId = 32, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 33, RoleId = 1, PermissionId = 33, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 34, RoleId = 1, PermissionId = 34, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 35, RoleId = 1, PermissionId = 35, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Role RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 36, RoleId = 1, PermissionId = 36, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 37, RoleId = 1, PermissionId = 37, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 38, RoleId = 1, PermissionId = 38, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 39, RoleId = 1, PermissionId = 39, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 40, RoleId = 1, PermissionId = 40, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Applicant evaluations RolePermissionMapping
            modelBuilder.Entity<RolePermissionMapping>().HasData(
                new RolePermissionMapping { Id = 41, RoleId = 3, PermissionId = 41, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 42, RoleId = 3, PermissionId = 42, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 43, RoleId = 3, PermissionId = 43, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 44, RoleId = 3, PermissionId = 44, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
                new RolePermissionMapping { Id = 45, RoleId = 3, PermissionId = 45, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );

            //Others
            modelBuilder.Entity<RolePermissionMapping>().HasData(
               new RolePermissionMapping { Id = 46, RoleId = 1, PermissionId = 8, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
               new RolePermissionMapping { Id = 47, RoleId = 4, PermissionId = 27, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
               new RolePermissionMapping { Id = 48, RoleId = 1, PermissionId = 31, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
               new RolePermissionMapping { Id = 49, RoleId = 1, PermissionId = 46, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now },
               new RolePermissionMapping { Id = 50, RoleId = 2, PermissionId = 11, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now }
            );
        }
    }
}
