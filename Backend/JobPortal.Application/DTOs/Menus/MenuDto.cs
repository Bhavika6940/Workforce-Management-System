namespace JobPortal.Application.DTOs.Menus
{
    public class MenuDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public List<MenuDto> ChildMenus { get; set; }
    }
}
