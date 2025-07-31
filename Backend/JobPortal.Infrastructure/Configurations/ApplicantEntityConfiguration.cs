using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations
{
    public class ApplicantEntityConfiguration : IEntityTypeConfiguration<Applicant>
    {
        public void Configure(EntityTypeBuilder<Applicant> builder)
        {
            //Required and length validation
            builder.Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.MiddleName)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.CreatedBy)
                .IsRequired();

            builder.Property(a => a.CreatedOn)
                .IsRequired();

            builder.Property(a => a.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(a => a.Email)
                .IsUnique();

            builder.HasIndex(a => a.Phone)
             .IsUnique();
        }
    }
}
