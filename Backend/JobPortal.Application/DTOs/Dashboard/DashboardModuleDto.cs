namespace JobPortal.Application.DTOs.Dashboard
{
    public class DashboardModuleDto
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;

        public object Data { get; set; } = default!;
    }
}
