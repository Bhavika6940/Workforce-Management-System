namespace JobPortal.Application.Interfaces.Shared
{
    public interface ICacheService
    {
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? absoluteExpiration = null);
        void Remove(string key);
    }
}