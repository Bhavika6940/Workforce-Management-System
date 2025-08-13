using JobPortal.Domain.Entities.Interview;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations
{
    public class InterviewScheduleEntityConfiguration : IEntityTypeConfiguration<InterviewSchedule>
    {
        public void Configure(EntityTypeBuilder<InterviewSchedule> builder)
        {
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
