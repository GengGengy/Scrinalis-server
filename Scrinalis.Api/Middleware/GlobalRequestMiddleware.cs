using Scrinalis.Domain.Exceptions;
using System.Diagnostics;
using System.Net;

namespace Scrinalis.Api.Middleware
{
    public sealed class GlobalRequestMiddleware(RequestDelegate next, ILogger<GlobalRequestMiddleware> log)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            try
            {
                await next(httpContext);
            }
            catch (ScrinalisException e) // 业务异常
            {
                log.LogError(e, $"{e.Message} [{traceId}] From {httpContext.Request.Path}");
                httpContext.Response.StatusCode = e.HttpStatus;
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    code = e.Code,
                    message = e.Message,
                    details = e.Details
                });
            }
            catch (Exception e) // 系统异常
            {
                log.LogError(e, $"UNKNOW_EXCEPTION [{traceId}] From {httpContext.Request.Path}");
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
