using JobPortal.Domain.Entities.Interviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Interviews
{
    public class InterviewRoundEntityConfiguration : IEntityTypeConfiguration<InterviewRound>
    {
        public void Configure(EntityTypeBuilder<InterviewRound> builder)
        {
            //Relationship Mapping 
            builder.HasKey(ird => ird.Id);

            builder.HasOne(ird => ird.InterviewSchedule)
                .WithMany(sch => sch.InterviewRounds)
                .HasForeignKey(ird => ird.InterviewScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required validation
            builder.Property(ir => ir.InterviewScheduleId)
                .IsRequired();

            builder.Property(ir => ir.InterviewerId)
                .IsRequired();

            builder.Property(ir => ir.InterviewRoundNumber)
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
