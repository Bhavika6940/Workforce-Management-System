using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.DTOs.Applicant
{
    public class ApplicantFileUploadDto
    {
        public int ApplicantId { get; set; }
        public IFormFile Resume { get; set; }
        public IFormFile CoverLetter { get; set; }
    }
}
