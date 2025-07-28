namespace JobPortal.Domain.Entities.Applicant
{
    public class ApplicantResumeMapping
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant applicant { get; set; }

        public int ResumeId { get; set; }
        public Resume resume { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}
