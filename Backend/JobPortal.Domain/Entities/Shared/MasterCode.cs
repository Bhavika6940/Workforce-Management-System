using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Shared
{
    public class MasterCode
    {
        public int Id { get; set; }
        public string CodeType { get; set; }
        public string CodeName { get; set; }
        public string DisplayName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
    }
}