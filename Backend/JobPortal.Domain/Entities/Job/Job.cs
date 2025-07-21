using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Job
{
    public class Job
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Department { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string JobDescription { get; set; }
        public decimal Salary { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsActive { get; set; }
        public ICollection<JobStatusMapping> JobStatusMappings { get; set; }
    }
}
