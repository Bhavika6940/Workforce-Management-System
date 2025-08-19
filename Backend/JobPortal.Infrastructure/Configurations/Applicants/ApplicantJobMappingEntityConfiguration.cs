using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace JobPortal.Infrastructure.Configurations.Applicants
{
    public class ApplicantJobMappingEntityConfiguration : IEntityTypeConfiguration<ApplicantJobMapping>
    {
        public void Configure(EntityTypeBuilder<ApplicantJobMapping> builder)
        {
            //Relationship Mapping
            builder.HasKey(ajm => ajm.Id);

            builder.HasIndex(jam => new { jam.ApplicantId, jam.JobId, jam.StatusCodeId })
                .IsUnique();

            builder.HasOne(ajm => ajm.Applicant)
                .WithMany(a => a.ApplicantJobMappings)
                .HasForeignKey(ajm => ajm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ajm => ajm.Job)
                .WithMany(a => a.ApplicantJobMappings)
                .HasForeignKey(ajm => ajm.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ajm => ajm.MasterCode)
                .WithMany()
                .HasForeignKey(ajm => ajm.StatusCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(ajm => ajm.ApplicantId)
                .IsRequired();

            builder.Property(ajm => ajm.CreatedBy)
                .IsRequired();

            builder.Property(ajm => ajm.CreatedOn)
                .IsRequired();
        }
    }
}
