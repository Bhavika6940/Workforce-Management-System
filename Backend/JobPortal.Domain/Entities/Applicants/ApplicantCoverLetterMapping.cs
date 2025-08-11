namespace JobPortal.Domain.Entities.Applicants
{
    public class ApplicantCoverLetterMapping
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; } = new();

        public int CoverLetterId { get; set; }
        public CoverLetter CoverLetter { get; set; } = new();

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
