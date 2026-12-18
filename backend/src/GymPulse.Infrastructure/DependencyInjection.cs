
using GymPulse.Application.Interfaces;
using GymPulse.Infrastructure.Persistence;
using GymPulse.Infrastructure.Repositories;
using GymPulse.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register date and time provider.
        services.AddSingleton<
            IDateTimeProvider, SystemDateTimeProvider>();

        // Read database connection string.
        var connectionString =
            configuration.GetConnectionString("GymPulseDb")
            ?? throw new InvalidOperationException(
                "Connection string 'GymPulseDb' was not found.");

        // Register Entity Framework Core.
        services.AddDbContext<GymPulseDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // Register repositories.
        services.AddScoped<
            IMemberRepository, MemberRepository>();

        return services;
    }
}
