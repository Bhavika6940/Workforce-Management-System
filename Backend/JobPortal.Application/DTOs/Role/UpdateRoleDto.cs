using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Role
{
    public class UpdateRoleDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "RoleDisplayNameIsRequired")]
        [StringLength(200, ErrorMessage = "RoleDisplayNameLenIsRequired")]
        public string DisplayName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        
        public List<PermissionStatusUpdate> Permissions { get; set; }
    }
}