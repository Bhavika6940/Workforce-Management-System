using JobPortal.Application.Interfaces.Shared;
using System.Net;
using System.Text.Json;

namespace JobPortal.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                var ipAddress = context.Connection.RemoteIpAddress?.ToString();

                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    var userContext = context.RequestServices.GetRequiredService<IUserContextService>();
                    var userId = userContext.GetCurrentUserId();
                    var username = userContext.GetUsername();
                    var path = context.Request.Path;

                    _logger.LogInformation("{ipAddress}_UserId_{UserId}_Username_{Username}_{Path}_logged_at_{Time}:",
                        ipAddress, userId, username, path, DateTime.UtcNow);
                }
                else
                {
                    _logger.LogInformation("{ipAddress}_anonymous_request_to_{Path}_at_{Time}", ipAddress, context.Request.Path, DateTime.UtcNow);
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled Exception");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    message = "An unexpected error occuured.",
                    detail = ex.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
