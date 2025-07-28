using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.DTOs.Resume
{
    public class ResumeUploadDto
    {
        public IFormFile File {  get; set; }
    }
}
