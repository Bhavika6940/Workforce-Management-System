using JobPortal.Application.Interfaces.Menus;
using JobPortal.Domain.Entities.Menus;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class MenuRepository : IMenuRepository
    {
        private readonly AppDBContext _dbContext;

        public MenuRepository(AppDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Menu>> GetMenusByUserIdAsync(int id)
        {
            var menus = await (from ur in _dbContext.UserRoleMappings 
                               join rm in _dbContext.RoleMenuMappings on ur.RoleId equals rm.RoleId
                               join m in _dbContext.Menus.Include(x => x.ChildMenus) on rm.MenuId equals m.Id
                               where ur.UserId == id
                               select m).Distinct().ToListAsync();
            return menus.Where(m => m.ParentMenuId == null && m.IsActive)
                .OrderBy(m => m.SortOrder)
                .ToList();
        }
    }
}
