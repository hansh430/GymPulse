namespace GymPulse.Domain.Entities;

public class Membership
{
    public Guid Id { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public Membership(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException(
                "End date cannot be earlier than start date.",
                nameof(endDate));
        }

        Id = Guid.NewGuid();
        StartDate = startDate;
        EndDate = endDate;
    }

    public bool IsActive(DateOnly currentDate)
    {
        return currentDate >= StartDate
            && currentDate <= EndDate;
    }
}