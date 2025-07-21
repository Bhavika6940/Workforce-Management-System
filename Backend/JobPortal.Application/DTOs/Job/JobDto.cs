using JobPortal.Domain.Entities.Shared;

namespace JobPortal.Application.DTOs.Job
{
    public class JobDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
        public string JobDescription { get; set; }
        public decimal? Salary { get; set; }
        public int StatusId { get; set; }
        public MasterCode Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsActive { get; set; }

    }
}
