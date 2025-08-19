using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Applicants
{
    public class ResumeEntityConfiguration : IEntityTypeConfiguration<Resume>
    {
        public void Configure(EntityTypeBuilder<Resume> builder)
        {
            //Required and length validation
            builder.Property(r => r.FilePath)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.FileName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.CreatedBy)
                .IsRequired();

            builder.Property(r => r.CreatedOn)
                .IsRequired();

            builder.Property(r => r.IsActive)
                .IsRequired();
        }
    }
}
