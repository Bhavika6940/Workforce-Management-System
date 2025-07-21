using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Shared
{
    public class MasterCode
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CodeType { get; set; }
        [Required]
        public string CodeName { get; set; }
        [Required]
        public string DisplayName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsActive { get; set; }
        [Required]
        public int SortOrder { get; set; }
    }
}