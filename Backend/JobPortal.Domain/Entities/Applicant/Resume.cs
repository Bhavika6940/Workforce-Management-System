using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Applicant
{
    public class Resume
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FilePath { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public string ContentType { get; set; }
        [Required]
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }
    }
}
