using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.MasterCodes
{
    public class UpdateMasterCodeDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "DisplayNameIsRequired")]
        [StringLength(200, ErrorMessage = "DisplayNameLengthInvalid")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "SortOrderIsRequired")]
        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
