using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.DTOs.File
{
    public class FileUploadDto
    {
        public int ApplicantId { get; set; }
        public IFormFile File {  get; set; }
        public string Type { get; set; }
    }
}
