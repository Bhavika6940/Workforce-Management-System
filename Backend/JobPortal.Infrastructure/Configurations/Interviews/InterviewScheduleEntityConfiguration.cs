using JobPortal.Domain.Entities.Interview;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Interviews
{
    public class InterviewScheduleEntityConfiguration : IEntityTypeConfiguration<InterviewSchedule>
    {
        public void Configure(EntityTypeBuilder<InterviewSchedule> builder)
        {
            //Interview Schedule
            builder.HasKey(isc => isc.Id);

            builder.HasOne(isc => isc.Job)
                .WithMany(j => j.InterviewSchedules)
                .HasForeignKey(isc => isc.JobId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(isc => isc.Job)
                .WithMany(j => j.InterviewSchedules)
                .HasForeignKey(isc => isc.JobId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(isc => isc.Applicant)
               .WithMany(a => a.InterviewSchedules)
               .HasForeignKey(isc => isc.ApplicantId)
               .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(isc => isc.ApplicantId)
                .IsRequired();

            builder.Property(isc => isc.JobId)
                .IsRequired();

            builder.Property(isc => isc.ApplicantEvaluationId)
                 .IsRequired();

            builder.Property(isc => isc.CreatedBy)
                .IsRequired();

            builder.Property(isc => isc.CreatedOn)
                .IsRequired();

            builder.Property(isc => isc.IsActive)
                .IsRequired();
        }
    }
}
