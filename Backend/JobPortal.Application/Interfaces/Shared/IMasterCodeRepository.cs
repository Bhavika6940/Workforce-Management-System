namespace JobPortal.Application.Interfaces.Shared
{
    public interface IMasterCodeRepository
    {
        Task<bool> IsValidCodeIdAsync(int id, string CodeType);
    }
}
