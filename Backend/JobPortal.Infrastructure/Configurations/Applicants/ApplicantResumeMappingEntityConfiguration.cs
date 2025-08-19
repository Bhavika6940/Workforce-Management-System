using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Applicants
{
    public class ApplicantResumeMappingEntityConfiguration : IEntityTypeConfiguration<ApplicantResumeMapping>
    {
        public void Configure(EntityTypeBuilder<ApplicantResumeMapping> builder)
        {
            //Relationship Mapping
            builder.HasOne(arm => arm.Applicant)
                .WithMany(a => a.ApplicantResumeMappings)
                .HasForeignKey(arm => arm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(arm => arm.Resume)
                .WithMany(r => r.ApplicantResumeMappings)
                .HasForeignKey(arm => arm.ResumeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(arm => arm.ApplicantId)
                .IsRequired();

            builder.Property(arm => arm.CreatedBy)
                .IsRequired();

            builder.Property(arm => arm.CreatedOn)
                .IsRequired();
        }
    }
}
