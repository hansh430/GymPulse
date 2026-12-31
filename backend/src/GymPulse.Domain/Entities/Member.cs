
namespace GymPulse.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public string PhoneNumber { get; private set; }

    public DateOnly DateOfBirth { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public bool IsActive { get; private set; }

    public Member(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        DateOnly dateOfBirth,
        DateTime createdAtUtc)
    {
        ValidateDetails(
            firstName,
            lastName,
            email,
            phoneNumber,
            dateOfBirth,
            DateOnly.FromDateTime(createdAtUtc));

        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PhoneNumber = phoneNumber.Trim();
        DateOfBirth = dateOfBirth;
        CreatedAtUtc = createdAtUtc;
        IsActive = true;
    }

    public void UpdateDetails(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        DateOnly dateOfBirth,
        DateOnly today)
    {
        ValidateDetails(
            firstName,
            lastName,
            email,
            phoneNumber,
            dateOfBirth,
            today);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PhoneNumber = phoneNumber.Trim();
        DateOfBirth = dateOfBirth;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    private static void ValidateDetails(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        DateOnly dateOfBirth,
        DateOnly today)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        if (dateOfBirth > today)
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.",
                nameof(dateOfBirth));
        }

        if (firstName.Trim().Length > 100 ||
            lastName.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Name cannot exceed 100 characters.");
        }

        if (email.Trim().Length > 256)
        {
            throw new ArgumentException(
                "Email cannot exceed 256 characters.");
        }

        if (phoneNumber.Trim().Length > 20)
        {
            throw new ArgumentException(
                "Phone number cannot exceed 20 characters.");
        }
    }
}
