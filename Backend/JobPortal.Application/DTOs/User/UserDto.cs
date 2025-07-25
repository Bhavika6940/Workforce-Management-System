using JobPortal.Domain.Entities.User;

namespace JobPortal.Application.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive  { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }= DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }=DateTime.Now;
        public ICollection<UserRoleMapping> UserRoleMapping { get; set; } = new List<UserRoleMapping>();

    }
}
