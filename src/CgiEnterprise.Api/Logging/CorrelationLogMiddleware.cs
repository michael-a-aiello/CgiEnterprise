using Serilog.Context;

namespace CgiEnterprise.Api.Logging;

public sealed class CorrelationLogMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        using (LogContext.PushProperty("RequestId", context.TraceIdentifier))
        using (LogContext.PushProperty("UserId", CorrelationUser.GetUserId(context.User)))
        {
            await next(context);
        }
    }
}
