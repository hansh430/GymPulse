using GymPulse.Application.Interfaces;

namespace GymPulse.Infrastructure.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateOnly Today =>
        DateOnly.FromDateTime(DateTime.Now);

    public DateTime UtcNow => DateTime.UtcNow;
}