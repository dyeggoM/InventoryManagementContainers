using System.Text.Json.Serialization;
using IMCAPI.DB;
using IMCAPI.DB.Repositories;
using IMCAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace IMCAPI.Startup;

public static class ApiServices
{
    public static void AddApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            var maxDepth = ItemHierarchyLimits.ResolveMaxDepth(builder.Configuration);
            options.JsonSerializerOptions.MaxDepth = Math.Max(64, ItemHierarchyLimits.JsonDepthFor(maxDepth));
        });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "IMCAPI", Version = "v1" });
        });

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<TenantScope>();
        builder.Services.AddSingleton<AuditSaveChangesInterceptor>();
        builder.Services.AddDbContext<ApplicationContext>((services, options) =>
            options.UseSqlite(connectionString)
                .AddInterceptors(services.GetRequiredService<AuditSaveChangesInterceptor>()));

        builder.Services.AddProblemDetails();
        builder.Services.AddScoped<AuthTokenService>();
        builder.Services.AddScoped<AuditLogWriter>();

        builder.Services.AddTransient(typeof(IRepository<>),typeof(BaseRepository<>));
        builder.Services.AddSingleton<AttachmentStorage>();
        builder.Services.AddScoped<ItemImporter>();
        builder.Services.AddScoped<ArchiveRetention>();
        builder.Services.AddSingleton<ArchiveRetentionSweeper>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<ArchiveRetentionSweeper>());
        builder.Services.AddScoped<SubcategoryPlacement>();
        builder.Services.AddScoped<ItemHierarchy>();
        builder.Services.AddScoped<ItemAttributes>();
        builder.Services.AddScoped<IdempotencyStore>();
    }
}
