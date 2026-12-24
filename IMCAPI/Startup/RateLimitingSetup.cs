namespace IMCAPI.Startup;

public static class RateLimitingSetup
{
    public static void AddAuthRateLimiting(this WebApplicationBuilder builder)
    {
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", context =>
            {
                var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
                var permitLimit = configuration.GetValue<int?>("Auth:RateLimit:PermitLimit") ?? 10;
                var windowSeconds = configuration.GetValue<int?>("Auth:RateLimit:WindowSeconds") ?? 60;
                return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueLimit = 0,
                    });
            });
        });
    }
}
