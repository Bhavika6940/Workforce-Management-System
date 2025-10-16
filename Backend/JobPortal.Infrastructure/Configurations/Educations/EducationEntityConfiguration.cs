using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Infrastructure.Configurations.Educations
{
    public class EducationEntityConfiguration : IEntityTypeConfiguration<Education>
    {
        public void Configure(EntityTypeBuilder<Education> builder)
        {

            builder.Property(e => e.ApplicantId)
                .IsRequired();

            builder.Property(e => e.SchoolOrInstituteName)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(e => e.BoardOrUniversity)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(e => e.CreatedBy)
                .IsRequired();

            builder.Property(e => e.CreatedOn)
                .IsRequired();

            builder.Property(e => e.IsActive)
                .IsRequired();
        }
    }
}
