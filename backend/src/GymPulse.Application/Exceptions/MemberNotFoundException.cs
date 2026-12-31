
namespace GymPulse.Application.Exceptions;

public class MemberNotFoundException : Exception
{
    public MemberNotFoundException(Guid memberId)
        : base($"Member with ID '{memberId}' was not found.")
    {
    }
}
