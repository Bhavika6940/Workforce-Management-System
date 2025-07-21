using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.User
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [Required] 
        public string Password{ get; set; }
        [Required]
        public string Email { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsActive { get; set; }
        public ICollection <UserRoleMapping> UserRoleMapping { get; set; } 
    }
}
