using JobPortal.Domain.Entities.Menus;

namespace JobPortal.Application.Interfaces.Menus
{
    public interface IMenuRepository
    {
        Task<IEnumerable<Menu>> GetMenusByUserIdAsync(int id); 
    }
}
