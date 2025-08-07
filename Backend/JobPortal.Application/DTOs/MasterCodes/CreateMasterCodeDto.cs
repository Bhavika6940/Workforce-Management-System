using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.MasterCodes
{
    public class CreateMasterCodeDto
    {
        [Required(ErrorMessage = "CodetypeIsRequired")]
        [StringLength(200, ErrorMessage = "CodetypeLengthInvalid")]
        public string CodeType { get; set; } = string.Empty;

        [Required(ErrorMessage = "CodeNameIsRequired")]
        [StringLength(200, ErrorMessage = "CodeNameLengthInvalid")]
        public string CodeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "DisplayNameIsRequired")]
        [StringLength(200, ErrorMessage = "DisplayNameLengthInvalid")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "SortOrderIsRequired")]
        public int SortOrder { get; set; }
    }
}
