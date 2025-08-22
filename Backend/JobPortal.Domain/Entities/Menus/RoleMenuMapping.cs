using JobPortal.Domain.Entities.Roles;

namespace JobPortal.Domain.Entities.Menus
{
    public class RoleMenuMapping
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public int MenuId { get; set; }
        public Menu Menu { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
