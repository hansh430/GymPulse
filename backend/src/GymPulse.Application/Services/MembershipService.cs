using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;

namespace GymPulse.Application.Services;

public class MembershipService : IMembershipService
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public MembershipService(
        IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    public bool IsMembershipActive(Membership membership)
    {
        ArgumentNullException.ThrowIfNull(membership);

        return membership.IsActive(_dateTimeProvider.Today);
    }

    public int GetRemainingDays(Membership membership)
    {
        ArgumentNullException.ThrowIfNull(membership);

        var today = _dateTimeProvider.Today;

        if (today > membership.EndDate)
        {
            return 0;
        }

        var effectiveStartDate = today < membership.StartDate
            ? membership.StartDate
            : today;

        return membership.EndDate.DayNumber
            - effectiveStartDate.DayNumber + 1;
    }
}