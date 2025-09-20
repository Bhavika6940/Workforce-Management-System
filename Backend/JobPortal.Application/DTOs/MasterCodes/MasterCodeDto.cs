namespace JobPortal.Application.DTOs.MasterCodes
{
    public class MasterCodeDto
    {
        public int Id { get; set; }
        public string CodeType { get; set; } = string.Empty;
        public string CodeName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
