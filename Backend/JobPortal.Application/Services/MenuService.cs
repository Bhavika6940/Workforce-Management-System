using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Menus;
using JobPortal.Application.Interfaces.Menus;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class MenuService : IMenuService
    {
        private readonly ILogger<MenuService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContext;

        public MenuService(ILogger<MenuService> logger, IUnitOfWork uow, IMapper mapper,
            IUserContextService userContext) 
        {
            _logger = logger;
            _uow = uow;
            _mapper = mapper;
            _userContext = userContext;
        }

        public async Task<Result<List<MenuDto>>> GetUserMenuAsync()
        {
            _logger.LogInformation("Get all menus called.");
            var currentUserId = _userContext.GetCurrentUserId();
            var menus = await _uow.Menus.GetMenusByUserIdAsync(currentUserId);
            if (menus == null)
            {
                _logger.LogWarning("Menus not found for get by user id method.");
                return Result<List<MenuDto>>.Fail("Menus not found.");
            }

            var result = _mapper.Map<List<MenuDto>>(menus);
            return Result<List<MenuDto>>.Success(result, "Menus by menuId retrieved successfully.");
        }
    }
}
