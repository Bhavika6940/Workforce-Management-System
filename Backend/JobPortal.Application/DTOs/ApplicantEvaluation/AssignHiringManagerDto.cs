namespace JobPortal.Application.DTOs.Interview
{
    public class AssignHiringManagerDto
    {
        public int HiringManagerId { get; set; }
        public int ApplicantId { get; set; }
        public int JobId { get; set; }
        public int StatusCodeId { get; set; }
    }
}