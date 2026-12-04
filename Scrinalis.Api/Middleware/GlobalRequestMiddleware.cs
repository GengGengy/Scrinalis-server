using Scrinalis.Domain.Exceptions;
using System.Diagnostics;
using System.Net;

namespace Scrinalis.Api.Middleware
{
    public sealed class GlobalRequestMiddleware(RequestDelegate next, ILogger<GlobalRequestMiddleware> log)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (ScrinalisException ex) // 业务异常
            {
                httpContext.Response.StatusCode = ex.HttpStatus;
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    code = ex.Code,
                    message = ex.Message,
                    details = ex.Details
                });
            }
            catch (Exception ex) // 系统异常
            {
                var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
                log.LogError(ex, $"UNKNOW_EXCEPTION [{traceId}] From {httpContext.Request.Path}");
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    code = "INTERNAL",
                    message = "系统异常",
                    traceId = traceId
                });
            }
        }
    }
}
