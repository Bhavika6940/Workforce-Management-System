using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Role
{
    public class UpdateRoleDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "RoleDisplayNameIsRequired")]
        [StringLength(200, ErrorMessage = "RoleDispNameLenIsRequired")]
        public string DisplayName { get; set; } = string.Empty;
        public List<PermissionStatusUpdate> Permissions { get; set; }
    }
}