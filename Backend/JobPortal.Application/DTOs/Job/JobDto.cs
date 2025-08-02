using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Application.DTOs.Job
{
    public class JobDto
    {
        public int Id { get; set; }
        public string JobCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal? Salary { get; set; } = 0.00m;
        public int StatusId { get; set; }
        public MasterCode Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }

    }
}
