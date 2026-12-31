using GymPulse.Application.Interfaces;
using GymPulse.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GymPulse.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IMemberService, MemberService>();
        return services;
    }
}