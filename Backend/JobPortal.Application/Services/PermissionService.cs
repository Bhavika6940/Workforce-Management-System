using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PermissionService> _logger;

        public PermissionService(IUnitOfWork uow, ILogger<PermissionService> logger) 
        {
            _logger = logger;
            _uow = uow;
        }

        public async Task<Result<List<string>>> GetUserPermissionsAsync(int userId)
        {
            var result = await _uow.Permissions.GetPermissionsAsync(userId);

            if (result == null)
            {
                _logger.LogWarning("Job not found.");
                return Result<List<string>>.Fail("Permissions not found");
            }

            return Result<List<string>>.Success(result, "Permissions retrieved successfully.");
        }
    }
}
