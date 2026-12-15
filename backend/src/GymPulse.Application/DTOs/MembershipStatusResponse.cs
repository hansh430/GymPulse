namespace GymPulse.Application.DTOs;

public class MembershipStatusResponse
{
    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsActive { get; set; }

    public int RemainingDays { get; set; }
}