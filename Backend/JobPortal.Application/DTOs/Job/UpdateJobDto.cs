namespace JobPortal.Application.DTOs.Job
{
    public class UpdateJobDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
        public string JobDescription { get; set; }
        public decimal Salary { get; set; }
        public int StatusId { get; set; }
        public string StatusCodeType { get; set; }
        public bool IsActive { get; set; }
    }
}
