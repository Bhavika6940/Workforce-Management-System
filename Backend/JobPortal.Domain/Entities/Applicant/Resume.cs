using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Applicant
{
    public class Resume
    {
        public int Id { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty ;
        public string ContentType { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public ICollection<ApplicantResumeMapping> ApplicantResumeMappings { get; set; }
    }
}
