namespace JobPortal.Domain.Entities.User
{
    public class UserRoleMapping
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = new User();

        public int RoleId { get; set; }
        public Role Role { get; set; } =  new Role();
        
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}
