namespace JobPortal.Domain.Entities.MasterCodes
{
    public class MasterCode
    {
        public int Id { get; set; }
        public string CodeType { get; set; } = string.Empty;
        public string CodeName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}