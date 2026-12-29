using HmmApp.Application.Services;
using HmmApp.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HmmApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<IEconomyService, EconomyService>();
        services.AddScoped<IKitchenService, KitchenService>();

        return services;
    }
}
