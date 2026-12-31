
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

    [Fact]
    public void UpdateDetails_WithValidDetails_ShouldUpdateMember()
    {
        // Arrange
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));

        // Act
        member.UpdateDetails(
            "Rohit",
            "Verma",
            "rohit@example.com",
            "9876543211",
            new DateOnly(1999, 6, 20),
            new DateOnly(2026, 12, 31));

        // Assert
        Assert.Equal("Rohit", member.FirstName);
        Assert.Equal("Verma", member.LastName);
        Assert.Equal("rohit@example.com", member.Email);
        Assert.Equal("9876543211", member.PhoneNumber);
        Assert.Equal(
            new DateOnly(1999, 6, 20),
            member.DateOfBirth);
    }

    [Fact]
    public void UpdateDetails_ShouldPreserveMemberIdentity()
    {
        // Arrange
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));

        var originalId = member.Id;
        var originalCreatedAt = member.CreatedAtUtc;

        // Act
        member.UpdateDetails(
            "Rohit",
            "Sharma",
            "rohit@example.com",
            "9876543211",
            new DateOnly(1998, 5, 15),
            new DateOnly(2026, 12, 31));

        // Assert
        Assert.Equal(originalId, member.Id);
        Assert.Equal(originalCreatedAt, member.CreatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_WithFutureDateOfBirth_ShouldThrowException()
    {
        // Arrange
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));

        // Act and Assert
        Assert.Throws<ArgumentException>(() =>
            member.UpdateDetails(
                "Rohit",
                "Sharma",
                "rohit@example.com",
                "9876543211",
                new DateOnly(2030, 1, 1),
                new DateOnly(2026, 12, 31)));

        Assert.Equal("Rahul", member.FirstName);
        Assert.Equal("rahul@example.com", member.Email);
    }

    [Fact]
    public void UpdateDetails_ShouldNormalizeMemberDetails()
    {
        // Arrange
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));

        // Act
        member.UpdateDetails(
            "  Rohit  ",
            "  Sharma  ",
            "  ROHIT@EXAMPLE.COM  ",
            "  9876543211  ",
            new DateOnly(1998, 5, 15),
            new DateOnly(2026, 12, 31));

        // Assert
        Assert.Equal("Rohit", member.FirstName);
        Assert.Equal("Sharma", member.LastName);
        Assert.Equal("rohit@example.com", member.Email);
        Assert.Equal("9876543211", member.PhoneNumber);
    }

    [Fact]
    public void UpdateDetails_ForInactiveMember_ShouldRemainInactive()
    {
        // Arrange
        var member = new Member(
            "Rahul",
            "Sharma",
            "rahul@example.com",
            "9876543210",
            new DateOnly(1998, 5, 15),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));

        member.Deactivate();

        // Act
        member.UpdateDetails(
            "Rohit",
            "Sharma",
            "rohit@example.com",
            "9876543211",
            new DateOnly(1998, 5, 15),
            new DateOnly(2026, 12, 31));

        // Assert
        Assert.False(member.IsActive);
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
