using JobPortal.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Users
{
    public class UserRoleMappingEntityConfiguration : IEntityTypeConfiguration<UserRoleMapping>
    {
        public void Configure(EntityTypeBuilder<UserRoleMapping> builder)
        {
            //Relationship Mapping
            builder.HasKey(urm => new { urm.Id });

            builder.HasIndex(urm => new { urm.UserId, urm.RoleId })
                .IsUnique();

            builder.HasOne(urm => urm.User)
                .WithMany(u => u.UserRoleMapping)
                .HasForeignKey(urm => urm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(urm => urm.Role)
                .WithMany(r => r.UserRoleMapping)
                .HasForeignKey(urm => urm.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(urm => urm.RoleId)
                .IsRequired();

            builder.Property(urm => urm.CreatedBy)
                .IsRequired();

            builder.Property(urm => urm.CreatedOn)
                .IsRequired();
        }
    }
}
