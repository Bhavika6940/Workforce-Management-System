using JobPortal.Domain.Entities.Users;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user, List<string> roleNames);
    }
}
