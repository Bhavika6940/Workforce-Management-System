using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs
{
    public class SetJobStatusDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "JobStatusIdIsRequired")]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "JobStatusTypeIsRequired")]
        public string StatusCodeType { get; set; } = string.Empty;
    }
}