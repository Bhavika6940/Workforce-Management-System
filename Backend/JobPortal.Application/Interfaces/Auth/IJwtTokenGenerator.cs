using JobPortal.Domain.Entities.User;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user, List<string> roleNames);
    }
}
