namespace IMCAPI.Startup;

public static class CorsSetup
{
    public static void AddConfiguredCors(this WebApplicationBuilder builder)
    {
        var allowedOrigins = (builder.Configuration["CORS:AllowedCors"] ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var allowAnyOrigin = allowedOrigins.Contains("*", StringComparer.Ordinal);
        if (allowAnyOrigin)
        {
            allowedOrigins = allowedOrigins.Where(origin => origin != "*").ToArray();
        }
        if (allowedOrigins.Length == 0 && !allowAnyOrigin && !builder.Environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "CORS:AllowedCors must name at least one origin, or '*' to accept any origin, outside Development.");
        }

        builder.Services.AddCors(confg =>
            confg.AddPolicy("AllowCors",
                p =>
                {
                    if (builder.Environment.IsDevelopment())
                    {
                        p.SetIsOriginAllowed(origin =>
                            IsLocalDevelopmentOrigin(origin)
                            || allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase));
                    }
                    else if (allowAnyOrigin)
                    {
                        p.SetIsOriginAllowed(_ => true);
                    }
                    else
                    {
                        p.WithOrigins(allowedOrigins);
                    }

                    p.WithMethods("POST", "PUT", "PATCH", "GET", "DELETE")
                     .AllowAnyHeader()
                     .AllowCredentials();

                }));
    }

    internal static bool AllowsAnyOrigin(IConfiguration configuration) =>
        (configuration["CORS:AllowedCors"] ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains("*", StringComparer.Ordinal);

    private static bool IsLocalDevelopmentOrigin(string origin)
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;
        if (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return true;
        if (!System.Net.IPAddress.TryParse(uri.Host, out var address)) return false;
        if (System.Net.IPAddress.IsLoopback(address)) return true;

        var bytes = address.GetAddressBytes();
        if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            return bytes[0] == 10
                || (bytes[0] == 192 && bytes[1] == 168)
                || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                || (bytes[0] == 169 && bytes[1] == 254);
        }

        return address.IsIPv6LinkLocal || (bytes[0] & 0xFE) == 0xFC;
    }
}
