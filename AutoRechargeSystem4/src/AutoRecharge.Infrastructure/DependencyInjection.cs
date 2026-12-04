using AutoRecharge.Application.Interfaces;
using AutoRecharge.Application.Services;
using AutoRecharge.Infrastructure.Persistence;
using AutoRecharge.Infrastructure.Repositories;
using AutoRecharge.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoRecharge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSql")
            ?? throw new InvalidOperationException("ConnectionStrings:PostgreSql is not configured.");

        services.AddDbContext<AutoRechargeDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.EnableRetryOnFailure(3)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ISecretProtector, DataProtectionSecretProtector>();

        services.AddScoped<AuthService>();
        services.AddScoped<UserManagementService>();
        services.AddScoped<ConfigurationService>();

        return services;
    }
}
