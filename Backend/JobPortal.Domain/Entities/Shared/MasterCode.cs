using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Shared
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
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
    }
}