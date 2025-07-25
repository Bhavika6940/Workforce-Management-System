namespace JobPortal.Domain.Entities.User
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public ICollection<UserRoleMapping> UserRoleMapping { get; set; } = new List<UserRoleMapping>();

    }
}
