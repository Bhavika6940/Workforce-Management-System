using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace JobPortal.Application.Interfaces.Shared
{
    public interface ICommon
    {
        int GetCurrentUserId();
    }
}
