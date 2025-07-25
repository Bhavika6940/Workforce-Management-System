using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.User
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        [Required] 
        public string Password{ get; set; }  
        [Required]
        public string Email { get; set; } = string.Empty ;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }
        public ICollection <UserRoleMapping> UserRoleMapping { get; set; } = new List<UserRoleMapping> ();
    }
}
