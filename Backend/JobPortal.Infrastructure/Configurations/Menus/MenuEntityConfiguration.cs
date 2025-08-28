using JobPortal.Domain.Entities.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Menus
{
    public class MenuEntityConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            //Required and length validation
            builder.Property(m => m.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            builder.Property(m => m.Route)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Icon)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.CreatedBy)
                .IsRequired();

            builder.Property(m => m.CreatedOn)
                .IsRequired();

            builder.Property(m => m.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(m => m.Title)
                .IsUnique();
        }
    }
}
