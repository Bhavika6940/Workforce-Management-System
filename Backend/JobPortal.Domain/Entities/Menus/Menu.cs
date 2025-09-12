namespace JobPortal.Domain.Entities.Menus
{
    public class Menu
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int? ParentMenuId { get; set; }
        public Menu ParentMenu { get; set; }
        public ICollection<Menu> ChildMenus { get; set; }
        public int SortOrder { get; set; }
        public bool IsUniversal { get; set; } = false;
        public ICollection<RoleMenuMapping> RoleMenuMappings { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
