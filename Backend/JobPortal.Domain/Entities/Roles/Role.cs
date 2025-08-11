using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.Roles
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public ICollection<UserRoleMapping> UserRoleMapping { get; set; } = new List<UserRoleMapping>();
        public ICollection<RolePermissionMapping> RolePermissionMapping { get; set; } = new List<RolePermissionMapping>();

    }
}
