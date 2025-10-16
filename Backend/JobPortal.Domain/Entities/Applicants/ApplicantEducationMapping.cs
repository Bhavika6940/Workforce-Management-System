using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Domain.Entities.Applicants
{
    public class ApplicantEducationMapping
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int EducationId { get; set; }
        public Education Education { get; set; }

        public int EducationCodeId { get; set; }
        public MasterCode EducationCode { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
