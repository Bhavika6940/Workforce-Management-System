using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Job
{
    public class Job
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string JobDescription { get; set; } = string.Empty;

        public decimal Salary { get; set; } = 0.00m;

        public int CreatedBy { get; set; }  
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public ICollection<JobStatusMapping> JobStatusMappings { get; set; } = new List<JobStatusMapping>();
    }
}
