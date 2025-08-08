using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.File
{
    public class FileUploadDto
    {
        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "FileIsRequired")]
        public IFormFile File {  get; set; }
    }
}
