namespace JobPortal.Application.Interfaces.Permissions
{
    public interface IPermissionRepository
    {
        Task<List<string>> GetPermissionsAsync(int userId);
    }
}
