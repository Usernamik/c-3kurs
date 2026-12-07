using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ApartmentRepository>();
        services.AddScoped<IApartmentRepository>(provider => provider.GetRequiredService<ApartmentRepository>());
        services.AddScoped<ApartmentQueries>();
        services.AddScoped<IApartmentQueries>(provider => provider.GetRequiredService<ApartmentQueries>());
        services.AddScoped<AmenityRepository>();
        services.AddScoped<IAmenityRepository>(provider => provider.GetRequiredService<AmenityRepository>());
        services.AddScoped<AmenityQueries>();
        services.AddScoped<IAmenityQueries>(provider => provider.GetRequiredService<AmenityQueries>());
        services.AddScoped<ApartmentImageRepository>();
        services.AddScoped<IApartmentImageRepository>(provider => provider.GetRequiredService<ApartmentImageRepository>());
        services.AddScoped<ApartmentImageQueries>();
        services.AddScoped<IApartmentImageQueries>(provider => provider.GetRequiredService<ApartmentImageQueries>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}
