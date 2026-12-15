using GymPulse.Domain.Entities;

namespace GymPulse.Application.Interfaces;

public interface IMembershipService
{
    bool IsMembershipActive(Membership membership);

    int GetRemainingDays(Membership membership);
}