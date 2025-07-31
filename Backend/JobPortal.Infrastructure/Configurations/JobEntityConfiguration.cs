using JobPortal.Domain.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations
{
    public class JobEntityConfiguration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            //Required and length validation
            builder.Property(j => j.JobCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(j => j.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.Department)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.JobDescription)
                .IsRequired();

            builder.Property(j => j.Location)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.CreatedBy)
                .IsRequired();

            builder.Property(j => j.CreatedOn)
                .IsRequired();

            builder.Property(j => j.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(j => j.JobCode)
                .IsUnique();
        }
    }
}
