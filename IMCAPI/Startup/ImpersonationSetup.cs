namespace IMCAPI.Startup;

public static class ImpersonationSetup
{
    public static void UseReadOnlyImpersonation(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var isImpersonating = context.User.HasClaim(claim => claim.Type == "act");
            var path = context.Request.Path.Value?.TrimEnd('/');
            var isStopImpersonation = string.Equals(path, "/api/auth/stop-impersonation",
                StringComparison.OrdinalIgnoreCase);
            var isRefresh = string.Equals(path, "/api/auth/refresh", StringComparison.OrdinalIgnoreCase);
            var isSafeMethod = HttpMethods.IsGet(context.Request.Method)
                || HttpMethods.IsHead(context.Request.Method) || HttpMethods.IsOptions(context.Request.Method);
            if (isImpersonating && !isSafeMethod && !isStopImpersonation && !isRefresh)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }
            await next();
        });
    }
}
