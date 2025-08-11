using JobPortal.Domain.Entities.Roles;

namespace JobPortal.Application.Interfaces.Roles
{
    public interface IRoleRepository
    {
        Task<Role> GetByNameAsync(string name);
        Task<Role> GetByIdAsync(int id);
        Task<List<Role>> GetAllAsync();
        Task AddAsync(Role Role);
        void Update(Role Role);
        void Delete(Role Role);
    }
}
