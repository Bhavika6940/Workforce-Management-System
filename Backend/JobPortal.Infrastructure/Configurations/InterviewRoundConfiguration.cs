using JobPortal.Domain.Entities.Interviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations
{
    public class InterviewRoundConfiguration : IEntityTypeConfiguration<InterviewRound>
    {
        public void Configure(EntityTypeBuilder<InterviewRound> builder)
        {
            //Required validation
            builder.Property(ir => ir.InterviewScheduleId)
                .IsRequired();

            builder.Property(ir => ir.InterviewerId)
                .IsRequired();

            builder.Property(ir => ir.InterviewRoundNumber)
                 .IsRequired();

            builder.Property(ir => ir.InterviewDate)
                .IsRequired();

            builder.Property(ir => ir.CreatedBy)
                .IsRequired();

            builder.Property(ir => ir.CreatedOn)
                .IsRequired();

            builder.Property(ir => ir.IsActive)
                .IsRequired();
        }
    }
}
