using JobPortal.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class UserSeeder
    {
        public static void SeedUsers(ModelBuilder modelBuilder)
        {
            //Seeding Admin User & UserRoleMapping 
            modelBuilder.Entity<User>().HasData(
                new User 
                {
                    Id = 1, Username = "admin", FirstName = "FNadmin", LastName = "LNadmin", Password = BCrypt.Net.BCrypt.HashPassword("admin123"), Email = "admin@jobportal.com", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true
                });

            modelBuilder.Entity<UserRoleMapping>().HasData(
                new UserRoleMapping
                {
                    Id = 1, RoleId = 1, UserId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now
                });
        }
    }
}
