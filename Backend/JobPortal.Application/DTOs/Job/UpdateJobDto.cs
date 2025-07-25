namespace JobPortal.Application.DTOs.Job
{
    public class UpdateJobDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal Salary { get; set; } = 0.00m;
        public int StatusId { get; set; }
        public string StatusCodeType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
