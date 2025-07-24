using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Job
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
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
