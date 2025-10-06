using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Permissions
{
    public interface IPermissionService
    {
        Task<Result<List<string>>> GetUserPermissionsAsync(int userId);
    }
}
