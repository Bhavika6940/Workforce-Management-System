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
            //Menu from mappings
            var roleMenus = await (from ur in _dbContext.UserRoleMappings
                                   join rm in _dbContext.RoleMenuMappings on ur.RoleId equals rm.RoleId
                                   join m in _dbContext.Menus.Include(x => x.ChildMenus) on rm.MenuId equals m.Id
                                   where ur.UserId == id
                                   select m).ToListAsync();

            //Universal menus (Logout etc.)
            var universalMenus = await _dbContext.Menus
                .Include(x => x.ChildMenus)
                .Where(m => m.IsUniversal).ToListAsync();

            //Merged both
            var menus = roleMenus.Union(universalMenus)
                .Where(m => m.ParentMenuId == null && m.IsActive)
                .OrderBy(m => m.SortOrder)
                .ToList();

            return menus;
        }
    }
}
