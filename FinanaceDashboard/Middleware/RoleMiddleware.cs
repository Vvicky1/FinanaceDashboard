using FinanaceDashboard.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanaceDashboard.Middleware
{
    public class RoleMiddleware
    {
        private readonly RequestDelegate _next;
        public RoleMiddleware(RequestDelegate next) { _next = next; }

        public async Task Invoke(HttpContext context, AppDbContext db)
        {
            var path = context.Request.Path.Value ?? "";
            var method = context.Request.Method;

            if (path.Contains("/api/users") && method == "POST")
            { await _next(context); return; }

            if (!context.Request.Headers.TryGetValue("X-User-Id",
                out var userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(
                    new { error = "Missing X-User-Id header" });
                return;
            }

            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
            if (user == null)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(
                    new { error = "User not found or inactive" });
                return;
            }

            context.Items["CurrentUser"] = user;
            context.Items["CurrentRole"] = user.Role;

            if (user.Role == "Viewer" && method != "GET")
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(
                    new { error = "Viewers can only view data." });
                return;
            }

            if (user.Role == "Analyst" &&
                path.Contains("/api/users") && method != "GET")
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(
                    new { error = "Analysts cannot manage users." });
                return;
            }

            await _next(context);
        }
    }
}
