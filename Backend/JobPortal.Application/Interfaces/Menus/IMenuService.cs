using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Menus;

namespace JobPortal.Application.Interfaces.Menus
{
    public interface IMenuService
    {
        Task<Result<List<MenuDto>>> GetUserMenuAsync();
    }
}
