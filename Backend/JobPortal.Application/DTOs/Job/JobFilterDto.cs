namespace JobPortal.Application.DTOs.Job
{
    public class JobFilterDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? JobDescription { get; set; }
        public decimal? Salary { get; set; }
    }
}
