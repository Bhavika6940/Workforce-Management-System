namespace JobPortal.Application.DTOs.Education
{
    public class EducationListDto
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public int EducationCodeId { get; set; }
        public string EducationType { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string SchoolOrInstituteName { get; set; } = string.Empty;
        public string BoardOrUniversity { get; set; } = string.Empty;
        public double Percentage { get; set; } = 00.00d;
        public double CGPA { get; set; } = 0.0d;
        public string? Grade { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now.Date;
        public DateTime EndDate { get; set; } = DateTime.Now.Date;
    }
}
