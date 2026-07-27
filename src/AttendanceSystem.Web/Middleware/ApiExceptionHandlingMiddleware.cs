using System.Net;

namespace AttendanceSystem.Web.Middleware;

/// <summary>將 /api 路徑下未攔截的例外統一轉換為 { message } JSON 回應，避免洩漏例外堆疊資訊。</summary>
public class ApiExceptionHandlingMiddleware(RequestDelegate next, ILogger<ApiExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (context.Request.Path.StartsWithSegments("/api"))
        {
            logger.LogError(ex, "未處理的例外發生於 {Path}", context.Request.Path);
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { message = "系統發生未預期的錯誤，請稍後再試" });
        }
    }
}
