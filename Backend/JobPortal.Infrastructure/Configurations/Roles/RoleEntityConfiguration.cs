using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Roles
{
    public class RoleEntityConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            //Required and length validation
            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            builder.Property(r => r.DisplayName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.CreatedBy)
                .IsRequired();

            builder.Property(r => r.CreatedOn)
                .IsRequired();

            builder.Property(r => r.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(r => r.Name)
                .IsUnique();
        }
    }
}
