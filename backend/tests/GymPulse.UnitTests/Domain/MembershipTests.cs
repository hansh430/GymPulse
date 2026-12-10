using GymPulse.Domain.Entities;
using Xunit;

namespace GymPulse.UnitTests.Domain;

public class MembershipTests
{
    [Fact]
    public void IsActive_WhenDateIsWithinMembership_ReturnsTrue()
    {
        // Arrange
        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var currentDate = new DateOnly(2026, 12, 15);

        // Act
        var result = membership.IsActive(currentDate);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsActive_WhenMembershipHasExpired_ReturnsFalse()
    {
        // Arrange
        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var currentDate = new DateOnly(2027, 1, 1);

        // Act
        var result = membership.IsActive(currentDate);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsActive_WhenMembershipHasNotStarted_ReturnsFalse()
    {
        // Arrange
        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var currentDate = new DateOnly(2026, 11, 30);

        // Act
        var result = membership.IsActive(currentDate);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Constructor_WhenEndDateIsBeforeStartDate_ThrowsException()
    {
        // Arrange
        var startDate = new DateOnly(2026, 12, 31);
        var endDate = new DateOnly(2026, 12, 1);

        // Act and Assert
        Assert.Throws<ArgumentException>(
            () => new Membership(startDate, endDate));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(31)]
    public void IsActive_OnMembershipBoundary_ReturnsTrue(int day)
    {
        // Arrange
        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var currentDate = new DateOnly(2026, 12, day);

        // Act
        var result = membership.IsActive(currentDate);

        // Assert
        Assert.True(result);
    }
}