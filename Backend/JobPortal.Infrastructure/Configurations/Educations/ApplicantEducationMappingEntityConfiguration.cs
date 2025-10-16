using JobPortal.Domain.Entities.Applicants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.Infrastructure.Configurations.Educations
{
    public class ApplicantEducationMappingEntityConfiguration : IEntityTypeConfiguration<ApplicantEducationMapping>
    {
        public void Configure(EntityTypeBuilder<ApplicantEducationMapping> builder)
        {
            //Required validation
            builder.Property(aem => aem.EducationId)
                .IsRequired();

            builder.Property(aem => aem.CreatedBy)
                .IsRequired();

            builder.Property(aem => aem.CreatedOn)
                .IsRequired();
        }
    }
}
