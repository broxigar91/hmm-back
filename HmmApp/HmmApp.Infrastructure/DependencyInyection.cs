using HmmApp.Application.Common.Interfaces;
using HmmApp.Domain.Data;
using HmmApp.Domain.Enums;
using HmmApp.Infrastructure.Notifications;
using HmmApp.Infrastructure.Options;
using HmmApp.Infrastructure.Services;
using HmmApp.Infrastructure.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HmmApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string webRootPath)
    {
        var connectionString = configuration.GetConnectionString("Supabase")
            ?? throw new InvalidOperationException(
                "No se ha encontrado la cadena de conexión Supabase.");

        services.AddDbContext<HmmDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly("HmmApp.Infrastructure");

                npgsqlOptions.MapEnum<EconomicEntryType>(
                    "economic_entry_type", "public");

                npgsqlOptions.MapEnum<PriorityLevel>(
                    "priority_level", "public");

                npgsqlOptions.MapEnum<ProductType>(
                    "product_type", "public");

                npgsqlOptions.MapEnum<TaskType>(
                    "task_type", "public");
            }));

        services.AddScoped<IHmmDbContext>(sp => sp.GetRequiredService<HmmDbContext>());

        services.Configure<JwtOptions>(options =>
        {
            var section = configuration.GetSection(JwtOptions.SectionName);
            options.Key = section[nameof(JwtOptions.Key)] ?? options.Key;
            options.Issuer = section[nameof(JwtOptions.Issuer)] ?? options.Issuer;
            options.Audience = section[nameof(JwtOptions.Audience)] ?? options.Audience;
            if (int.TryParse(section[nameof(JwtOptions.ExpirationMinutes)], out var expirationMinutes))
            {
                options.ExpirationMinutes = expirationMinutes;
            }
        });
        services.Configure<WebPushOptions>(options =>
        {
            var section = configuration.GetSection(WebPushOptions.SectionName);
            options.PublicKey = section[nameof(WebPushOptions.PublicKey)] ?? options.PublicKey;
            options.PrivateKey = section[nameof(WebPushOptions.PrivateKey)] ?? options.PrivateKey;
            options.Subject = section[nameof(WebPushOptions.Subject)] ?? options.Subject;
        });
        services.AddSingleton<IPushNotificationQueue, PushNotificationQueue>();
        services.AddHostedService<PushNotificationWorker>();

        services.AddSingleton<Services.Interfaces.IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<Services.Interfaces.IJwtTokenService, JwtTokenService>();
        services.AddSingleton<Services.Interfaces.IAvatarStorageService>(_ => new LocalAvatarStorageService(webRootPath));

        return services;
    }
}
