using JobPortal.Domain.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Jobs
{
    public class JobStatusMappingEntityConfiguration : IEntityTypeConfiguration<JobStatusMapping>
    {
        public void Configure(EntityTypeBuilder<JobStatusMapping> builder)
        {
            //Relationship Mapping
            builder.HasOne(jsm => jsm.Job)
                .WithMany(j => j.JobStatusMappings)
                .HasForeignKey(jsm => jsm.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(jsm => jsm.MasterCode)
                .WithMany()
                .HasForeignKey(jsm => jsm.MasterCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(rpm => rpm.JobId)
                .IsRequired();

            builder.Property(rpm => rpm.CreatedBy)
                .IsRequired();

            builder.Property(rpm => rpm.CreatedOn)
                .IsRequired();

            builder.Property(rpm => rpm.MasterCodeId)
                .IsRequired();
        }
    }
}
