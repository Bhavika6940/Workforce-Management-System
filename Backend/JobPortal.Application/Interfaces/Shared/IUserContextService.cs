namespace JobPortal.Application.Interfaces.Shared
{
    public interface IUserContextService
    {
        int GetCurrentUserId();
        string GetUsername();
        string GetUserRole();
    }
}