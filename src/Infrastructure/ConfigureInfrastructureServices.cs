using Application.Common.Interfaces;
using Infrastructure.Email;
using Infrastructure.Options;
using Infrastructure.Persistence;
using Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<FileStorageSettings>(configuration.GetSection("FileStorage"));

        services.AddSingleton<IEmailSendingService, SmtpEmailSendingService>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddPersistenceServices(configuration);
    }
}
