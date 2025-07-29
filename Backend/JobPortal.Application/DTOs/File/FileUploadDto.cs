using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.DTOs.File
{
    public class FileUploadDto
    {
        public int ApplicantId { get; set; }
        public IFormFile Resume {  get; set; }
        public IFormFile CoverLetter { get; set; }
    }
}
