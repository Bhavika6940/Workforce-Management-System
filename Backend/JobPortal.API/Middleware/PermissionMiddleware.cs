using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobPortal.API.Middleware
{
    public class PermissionMiddleware
    {
        private readonly RequestDelegate _next;

        public PermissionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        private static readonly HashSet<string> _excludedPaths = new HashSet<string>()
        {
            "/api/auth/login",
            "/api/auth/refresh-token",
            "/api/auth/logout",
            "/api/auth/reset-password",
            "/api/auth/forgot-password",
            "/api/menu/get",
            "/api/types/get",
            "/api/types/get/all",
            "/api/users/get/all",
            "/api/job/get/all",
            "/api/applicant/get/all",
            "/swagger"
        };

        public async Task InvokeAsync(HttpContext context, AppDBContext db)
        {
            var enpoint = context.GetEndpoint();

            if (enpoint == null)
            {
                await _next(context);
                return;
            }
            var path = context.Request.Path.Value?.ToLower();

            if (!string.IsNullOrEmpty(path))
            {
                foreach(var exclude in _excludedPaths)
                {
                    if (path.StartsWith(exclude))
                    {
                        await _next(context);
                        return;
                    }
                }
            }

            var routeValues = context.Request.RouteValues;
            var controller = routeValues["controller"]?.ToString();
            var action = routeValues["action"]?.ToString();

            if (controller == null || action == null)
            {
                await _next(context);
            }

            //Convert to a permission string like User.Create 
            var requiredPermission = $"{controller}.{action}";

            //Get role from claims
            var roleName = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(roleName))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Your session has expired or you do not have permission to access this page. Please log in again.");
                return;
            }

            //checked if role has the permission
            var hasPermission = await db.RolePermissionMappings
                .Include(rpm => rpm.Permission)
                .Include(rpm => rpm.Role)
                .AnyAsync(rpm => rpm.Role.Name == roleName
                && rpm.Permission.Name == requiredPermission
                && rpm.Permission.IsActive);

            if (!hasPermission)
            {
                context.Response.StatusCode= StatusCodes.Status403Forbidden;
            }

            await _next(context);
        }
    }
}
