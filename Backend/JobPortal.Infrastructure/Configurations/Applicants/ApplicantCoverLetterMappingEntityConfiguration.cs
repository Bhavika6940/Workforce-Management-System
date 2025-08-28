using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Applicants
{
    public class ApplicantCoverLetterMappingEntityConfiguration : IEntityTypeConfiguration<ApplicantCoverLetterMapping>
    {
        public void Configure(EntityTypeBuilder<ApplicantCoverLetterMapping> builder)
        {
            //Relationship Mapping
            builder.HasOne(acm => acm.Applicant)
                .WithMany(a => a.ApplicantCoverLetterMappings)
                .HasForeignKey(acm => acm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(acm => acm.CoverLetter)
                .WithMany(r => r.ApplicantCoverLetterMappings)
                .HasForeignKey(acm => acm.CoverLetterId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(acm => acm.ApplicantId)
                .IsRequired();

            builder.Property(acm => acm.CreatedBy)
                .IsRequired();

            builder.Property(acm => acm.CreatedOn)
                .IsRequired();
        }
    }
}
