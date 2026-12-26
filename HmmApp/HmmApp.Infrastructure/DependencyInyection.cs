using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using HmmApp.Domain.Data;
using HmmApp.Domain.Enums;

namespace HmmApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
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

        return services;
    }
}