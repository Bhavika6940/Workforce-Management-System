using JobPortal.Domain.Entities;

namespace JobPortal.Application.DTOs.Job
{
    public class JobListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
        public string JobDescription { get; set; }
        public decimal? Salary { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
