namespace JobPortal.Application.DTOs.Reports
{
    public class OpenJobPositionReportDto
    {
        public string JobCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}