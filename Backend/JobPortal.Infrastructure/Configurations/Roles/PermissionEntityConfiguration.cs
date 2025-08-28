using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Roles
{
    public class PermissionEntityConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            //Required and length validation
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.DisplayName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.CreatedBy)
                .IsRequired();

            builder.Property(p => p.CreatedOn)
                .IsRequired();

            builder.Property(p => p.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(p => p.Name)
                .IsUnique();
        }
    }
}
