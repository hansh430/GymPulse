namespace GymPulse.Application.Interfaces;

public interface IDateTimeProvider
{
    DateOnly Today { get; }

    DateTime UtcNow { get; }
}