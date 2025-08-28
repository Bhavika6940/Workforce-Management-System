using JobPortal.Domain.Entities.MasterCodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.MasterCodes
{
    public class MasterCodeEntityConfiguration : IEntityTypeConfiguration<MasterCode>
    {
        public void Configure(EntityTypeBuilder<MasterCode> builder)
        {
            //Required and length validation
            builder.Property(m => m.CodeName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.CodeType)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.DisplayName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.CreatedBy)
                .IsRequired();

            builder.Property(m => m.CreatedOn)
                .IsRequired();

            builder.Property(m => m.IsActive)
                .IsRequired();
        }

    }
}
