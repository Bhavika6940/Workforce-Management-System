namespace JobPortal.Application.DTOs.Role
{
    public class PermissionWithStatusDto
    {
        public int PermissionId { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public bool IsActive { get; set; }
    }
}
