using JobPortal.Domain.Entities;

namespace JobPortal.Application.DTOs.Job
{
    public class JobListDto
    {
        public int Id { get; set; }
        public string JobCode { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal? Salary { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}
