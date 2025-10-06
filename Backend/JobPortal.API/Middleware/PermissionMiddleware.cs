using JobPortal.API.Common;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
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

        //private static readonly HashSet<string> _excludedPaths = new HashSet<string>()
        //{
        //    "/api/auth/login",
        //    "/api/auth/refresh-token",
        //    "/api/auth/logout",
        //    "/api/auth/reset-password",
        //    "/api/auth/forgot-password",
        //    "/api/menu/get",
        //    "/api/types/get",
        //    "/api/types/get/all",
        //    "/api/users/get/all",
        //    "/api/job/get/all",
        //    "/api/applicant/get/all",
        //    "/swagger"
        //};

        public async Task InvokeAsync(HttpContext context, AppDBContext db)
        {
            //Get called api endpoint 
            var enpoint = context.GetEndpoint();
            if (enpoint == null)
            {
                await _next(context);
                return;
            }

            ////Excluded path to get all
            //var path = context.Request.Path.Value?.ToLower();
            //if (!string.IsNullOrEmpty(path))
            //{
            //    foreach (var exclude in _excludedPaths)
            //    {
            //        if (path.StartsWith(exclude))
            //        {
            //            await _next(context);
            //            return;
            //        }
            //    }
            //}

            var requiredPermissions = enpoint.Metadata.GetOrderedMetadata<HasPermissionAttribute>()
                            .Select(p => p.Permission)
                            .ToList();

            if (!requiredPermissions.Any()) 
            {
                await _next(context);
                return;
            }

            //Get claims and find user id
            var claim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (claim == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized Access.");
                return;
            }
            var userId = int.Parse(claim.Value);
            
            //Get Permission Service
            var permissionService = context.RequestServices.GetRequiredService<IPermissionService>();
            var userPermission = await permissionService.GetUserPermissionsAsync(userId);
            if(!requiredPermissions.All(rp => userPermission.Data.Contains(rp)))
            {
                context.Response.StatusCode= StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Forbidden you don't have permission.");
                return;
            }

            await _next(context);
        }
    }
}