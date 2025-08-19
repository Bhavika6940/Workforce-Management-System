using JobPortal.Domain.Entities.ApplicantEvaluations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.ApplicantEvaluations
{
    public class ApplicantEvaluationEntityConfiguration : IEntityTypeConfiguration<ApplicantEvaluation>
    {
        public void Configure(EntityTypeBuilder<ApplicantEvaluation> builder)
        {
            //Required validation
            builder.Property(a => a.HiringManagerId)
                .IsRequired();

            builder.Property(a => a.JobId)
                .IsRequired();

            builder.Property(a => a.StatusCodeId)
                .IsRequired();
        }
    }
}
