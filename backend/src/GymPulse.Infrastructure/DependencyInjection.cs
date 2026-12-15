using GymPulse.Application.Interfaces;
using GymPulse.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GymPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddSingleton<
            IDateTimeProvider, SystemDateTimeProvider>();

        return services;
    }
}