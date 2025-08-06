namespace JobPortal.Domain.Entities.Applicants
{
    public class ApplicantResumeMapping
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int ResumeId { get; set; }
        public Resume Resume { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
