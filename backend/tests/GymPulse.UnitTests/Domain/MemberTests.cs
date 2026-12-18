
using GymPulse.Domain.Entities;
using Xunit;

namespace GymPulse.UnitTests.Domain;

public class MemberTests
{
    private static readonly DateTime FixedUtcNow =
        new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_ValidData_ShouldCreateMember()
    {
        // Arrange
        var dateOfBirth = new DateOnly(1998, 5, 15);

        // Act
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            dateOfBirth,
            FixedUtcNow);

        // Assert
        Assert.NotEqual(Guid.Empty, member.Id);
        Assert.Equal("Rahul", member.FirstName);
        Assert.Equal("Sharma", member.LastName);
        Assert.Equal("rahul@example.com", member.Email);
        Assert.Equal("9876543210", member.PhoneNumber);
        Assert.Equal(dateOfBirth, member.DateOfBirth);
        Assert.Equal(FixedUtcNow, member.CreatedAtUtc);
        Assert.True(member.IsActive);
    }

    [Fact]
    public void Constructor_ShouldNormalizeMemberDetails()
    {
        // Act
        var member = new Member(
            " Rahul ",
            " Sharma ",
            " RAHUL@EXAMPLE.COM ",
            " 9876543210 ",
            new DateOnly(1998, 5, 15),
            FixedUtcNow);

        // Assert
        Assert.Equal("Rahul", member.FirstName);
        Assert.Equal("Sharma", member.LastName);
        Assert.Equal("rahul@example.com", member.Email);
        Assert.Equal("9876543210", member.PhoneNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_InvalidFirstName_ShouldThrowException(
        string firstName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Member(
                firstName,
                "Sharma",
                "rahul@example.com",
                "9876543210",
                new DateOnly(1998, 5, 15),
                FixedUtcNow));
    }

    [Fact]
    public void Constructor_FutureDateOfBirth_ShouldThrowException()
    {
        // Arrange
        var futureDate =
            DateOnly.FromDateTime(FixedUtcNow).AddDays(1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Member(
                "Rahul",
                "Sharma",
                "rahul@example.com",
                "9876543210",
                futureDate,
                FixedUtcNow));
    }

    [Fact]
    public void Constructor_FirstNameTooLong_ShouldThrowException()
    {
        // Arrange
        var firstName = new string('A', 101);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Member(
                firstName,
                "Sharma",
                "rahul@example.com",
                "9876543210",
                new DateOnly(1998, 5, 15),
                FixedUtcNow));
    }

    [Fact]
    public void Constructor_EmailTooLong_ShouldThrowException()
    {
        // Arrange
        var email = new string('a', 257);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Member(
                "Rahul",
                "Sharma",
                email,
                "9876543210",
                new DateOnly(1998, 5, 15),
                FixedUtcNow));
    }

    [Fact]
    public void Constructor_PhoneNumberTooLong_ShouldThrowException()
    {
        // Arrange
        var phoneNumber = new string('1', 21);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Member(
                "Rahul",
                "Sharma",
                "rahul@example.com",
                phoneNumber,
                new DateOnly(1998, 5, 15),
                FixedUtcNow));
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var member = CreateMember();

        // Act
        member.Deactivate();

        // Assert
        Assert.False(member.IsActive);
    }

    [Fact]
    public void Activate_InactiveMember_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var member = CreateMember();
        member.Deactivate();

        // Act
        member.Activate();

        // Assert
        Assert.True(member.IsActive);
    }

    private static Member CreateMember()
    {
        return new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            FixedUtcNow);
    }
}
