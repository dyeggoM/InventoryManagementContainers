using System.Text;
using IMCAPI.DB;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IMCAPI.Startup;

public static class AuthSetup
{
    internal static bool AllowsPlainHttp(IConfiguration configuration) =>
        ReadPlainHttp(configuration).Allowed;

    internal static PlainHttpValue ReadPlainHttp(IConfiguration configuration)
    {
        var configValue = configuration["Auth:AllowPlainHttp"];
        if (IsMeaningful(configValue))
            return Parse(configValue!, "Auth:AllowPlainHttp");
        var envValue = Environment.GetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP");
        if (IsMeaningful(envValue))
            return Parse(envValue!, "AUTH_ALLOW_PLAIN_HTTP");
        return new PlainHttpValue(false, false, null, null);
    }

    private static bool IsMeaningful(string? value) => !string.IsNullOrWhiteSpace(value);

    private static PlainHttpValue Parse(string value, string source)
    {
        switch (value.Trim().ToLowerInvariant())
        {
            case "true":
            case "1":
            case "yes":
            case "on":
                return new PlainHttpValue(true, false, value, source);
            case "false":
            case "0":
            case "no":
            case "off":
                return new PlainHttpValue(false, false, value, source);
            default:
                return new PlainHttpValue(false, true, value, source);
        }
    }

    internal readonly record struct PlainHttpValue(bool Allowed, bool Unrecognized, string? Raw, string? Source);

    public static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        var jwtKey = builder.Configuration["Auth:Jwt:Key"] ?? Environment.GetEnvironmentVariable("AUTH_JWT_KEY")
            ?? throw new InvalidOperationException("Configure Auth:Jwt:Key or AUTH_JWT_KEY.");

        const string publishedDevelopmentKey = "dev-lan-signing-key-at-least-32-bytes-long";
        if (!builder.Environment.IsDevelopment() && string.Equals(jwtKey, publishedDevelopmentKey, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "AUTH_JWT_KEY is the development key published in scripts/dev-lan.sh: any reader of the "
                + "repository could mint tokens with it. Set a key of its own outside Development.");
        }
        var jwtIssuer = builder.Configuration["Auth:Jwt:Issuer"] ?? Environment.GetEnvironmentVariable("AUTH_JWT_ISSUER")
            ?? throw new InvalidOperationException("Configure Auth:Jwt:Issuer or AUTH_JWT_ISSUER.");
        if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
            throw new InvalidOperationException("Auth:Jwt:Key must contain at least 32 UTF-8 bytes.");

        builder.Services.AddIdentityCore<IdentityUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtIssuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = System.Security.Claims.ClaimTypes.Name,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context => ValidateTokenAsync(context)
                };
            });
    }

    private static async Task ValidateTokenAsync(TokenValidatedContext context)
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationContext>();
        var principal = context.Principal!;
        var org = principal.FindFirst("org")?.Value;
        if (!int.TryParse(org, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var organizationId)
            || !await db.Constants.ForOrganization(0).AsNoTracking().AnyAsync(row =>
                row.Id == organizationId && row.Group == "Organization" && row.IsActive))
        {
            context.Fail("The organization is no longer active.");
            return;
        }
        var subjectId = principal.FindFirst("sub")?.Value
            ?? principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var actorId = principal.FindFirst("act")?.Value;
        var stoppingImpersonation = string.Equals(context.Request.Path.Value?.TrimEnd('/'),
            "/api/auth/stop-impersonation", StringComparison.OrdinalIgnoreCase);
        var ids = (stoppingImpersonation && actorId is not null ? new[] { actorId }
            : new[] { subjectId, actorId })
            .Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToArray();
        var inactive = await db.UserProfiles.AsNoTracking()
            .AnyAsync(profile => ids.Contains(profile.UserId) && !profile.IsActive);
        if (inactive) context.Fail("The user account is inactive.");

        if (actorId is not null)
        {
            var sessionId = principal.FindFirst("imp_sid")?.Value;
            var live = !string.IsNullOrWhiteSpace(sessionId) && await db.ImpersonationSessions.ForOrganization(organizationId)
                .AsNoTracking()
                .AnyAsync(session => session.Id == sessionId
                    && session.ActorUserId == actorId
                    && session.EndedAtUtc == null
                    && session.ExpiresAtUtc > DateTime.UtcNow);
            if (!live) context.Fail("The impersonation has ended.");
        }

        //
        var stamp = principal.FindFirst("sstamp")?.Value;
        if (string.IsNullOrEmpty(stamp) || string.IsNullOrEmpty(subjectId))
        {
            context.Fail("The session is no longer valid.");
        }
        else
        {
            var users = context.HttpContext.RequestServices
                .GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Microsoft.AspNetCore.Identity.IdentityUser>>();
            var subject = await users.FindByIdAsync(subjectId);
            if (subject is null
                || !string.Equals(subject.SecurityStamp, stamp, StringComparison.Ordinal))
                context.Fail("The session is no longer valid.");
        }
    }
}
