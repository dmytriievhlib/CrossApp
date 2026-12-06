using System;
using System.IO;

using Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        string connectionString =
            configuration.GetConnectionString("AppDb")
            ?? throw new InvalidOperationException(
                "Connection string 'AppDb' не знайдено.");

        string databasePath = connectionString
            .Replace("Data Source=", "", StringComparison.OrdinalIgnoreCase)
            .Trim();

        if (!Path.IsPathRooted(databasePath))
        {
            databasePath = Path.Combine(
                contentRootPath,
                databasePath);
        }

        string? directory = Path.GetDirectoryName(databasePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        string resolvedConnectionString =
            $"Data Source={databasePath}";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(resolvedConnectionString));

        services.AddScoped<Core.Abstractions.ICatalogStore, EfCatalogStore>();

        return services;
    }
}
