using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Roles
{
    public class RolePermissionMappingEntityConfiguration : IEntityTypeConfiguration<RolePermissionMapping>
    {
        public void Configure(EntityTypeBuilder<RolePermissionMapping> builder)
        {
            //Relationship Mapping
            builder.HasKey(rpm => rpm.Id);

            builder.HasIndex(rpm => new { rpm.RoleId, rpm.PermissionId }).IsUnique();

            builder.HasOne(rpm => rpm.Role)
                .WithMany(r => r.RolePermissionMapping)
                .HasForeignKey(rpm => rpm.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(rpm => rpm.Permission)
                .WithMany(r => r.RolePermissionMapping)
                .HasForeignKey(rpm => rpm.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(rpm => rpm.RoleId)
                .IsRequired();

            builder.Property(rpm => rpm.PermissionId)
                .IsRequired();

            builder.Property(rpm => rpm.CreatedBy)
                .IsRequired();

            builder.Property(rpm => rpm.CreatedOn)
                .IsRequired();

            builder.Property(rpm => rpm.IsActive)
                .IsRequired();
        }
    }
}
