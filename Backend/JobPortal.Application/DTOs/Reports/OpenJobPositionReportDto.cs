namespace JobPortal.Application.DTOs.Reports
{
    public class OpenJobPositionReportDto
    {
        public string JobCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal? Salary { get; set; } = 0.00m;
        public string lastUpdatedDate { get; set; } = string.Empty;
        public string lastUpdatedBy { get; set; } = string.Empty;
    }
}