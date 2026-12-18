
namespace GymPulse.Application.Exceptions;

public class DuplicateMemberException : Exception
{
    public DuplicateMemberException()
        : base("A member with this email already exists.")
    {
    }
}
