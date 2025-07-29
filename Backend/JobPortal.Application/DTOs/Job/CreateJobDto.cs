using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Job
{
    public class CreateJobDto
    {
        [Required(ErrorMessage = "JobCodeIsRequired")]
        [StringLength(50, ErrorMessage = "JobCodeLengthInvalid")]
        public string JobCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "JobTitleIsRequired")]
        [StringLength(200, ErrorMessage = "JobTitleLengthInvalid")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "JobDeptIsRequired")]
        [StringLength(200, ErrorMessage = "JobDeptLengthInvalid")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "JobLocIsRequired")]
        [StringLength(200, ErrorMessage = "JobLocLengthInvalid")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "JobDescIsRequired")]
        public string JobDescription { get; set; } = string.Empty;

        public decimal Salary { get; set; } = 0.00m;

        [Required(ErrorMessage = "JobStatusIdIsRequired")]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "JobStatusTypeIsRequired")]
        public string StatusCodeType { get; set; } = string.Empty;
        
        public bool IsActive { get; set; }
    }
}
