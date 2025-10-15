using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace JobPortal.Infrastructure.Configurations.Applicants
{
    public class ApplicantEntityConfiguration : IEntityTypeConfiguration<Applicant>
    {
        public void Configure(EntityTypeBuilder<Applicant> builder)
        {
            //Relationship Mapping
            builder.HasOne(s => s.IdentificationCode)
                .WithMany()
                .HasForeignKey(s => s.IdentificationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.CityCode)
                .WithMany()
                .HasForeignKey(s => s.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.StateCode)
                .WithMany()
                .HasForeignKey(s => s.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.CountryCode)
                .WithMany()
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Required and length validation
            builder.Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.MiddleName)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.TotalExperience)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.CreatedBy)
                .IsRequired();

            builder.Property(a => a.CreatedOn)
                .IsRequired();

            builder.Property(a => a.IsActive)
                .IsRequired();

            //unique constraints
            builder.HasIndex(a => a.Email)
                .IsUnique();

            builder.HasIndex(a => a.Phone)
             .IsUnique();
        }
    }
}
