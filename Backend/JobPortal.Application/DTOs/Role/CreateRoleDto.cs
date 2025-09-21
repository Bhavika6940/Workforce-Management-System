using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Role
{
    public class CreateRoleDto
    {
        [Required(ErrorMessage = "RoleNameIsRequired")]
        [StringLength(200, ErrorMessage = "RoleNameLengthIsRequired")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "RoleDisplayNameIsRequired")]
        [StringLength(200, ErrorMessage = "RoleDisplayNameLenIsRequired")]
        public string DisplayName { get; set; } = string.Empty;
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
