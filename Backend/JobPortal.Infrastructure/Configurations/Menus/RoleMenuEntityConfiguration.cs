using JobPortal.Domain.Entities.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Menus
{
    public class RoleMenuEntityConfiguration : IEntityTypeConfiguration<RoleMenuMapping>
    {
        public void Configure(EntityTypeBuilder<RoleMenuMapping> builder)
        {
            //Relationship Mapping
            builder.HasKey(rmm => rmm.Id);
            
            builder.HasIndex(rmm => new { rmm.RoleId, rmm.MenuId }).IsUnique();

            //Required validation
            builder.Property(m => m.MenuId)
                  .IsRequired();

            builder.Property(m => m.RoleId)
                .IsRequired();

            builder.Property(m => m.CreatedBy)
                .IsRequired();

            builder.Property(m => m.CreatedOn)
                .IsRequired();
        }
    }
}
