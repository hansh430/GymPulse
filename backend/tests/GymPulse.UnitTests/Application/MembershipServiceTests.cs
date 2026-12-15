using GymPulse.Application.Interfaces;
using GymPulse.Application.Services;
using GymPulse.Domain.Entities;
using Moq;
using Xunit;

namespace GymPulse.UnitTests.Application;

public class MembershipServiceTests
{
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;

    private readonly MembershipService _membershipService;

    public MembershipServiceTests()
    {
        _dateTimeProviderMock =
            new Mock<IDateTimeProvider>();

        _membershipService = new MembershipService(
            _dateTimeProviderMock.Object);
    }

    [Fact]
    public void IsMembershipActive_WhenMembershipIsValid_ReturnsTrue()
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2026, 12, 15));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .IsMembershipActive(membership);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsMembershipActive_WhenMembershipExpired_ReturnsFalse()
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2027, 1, 1));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .IsMembershipActive(membership);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsMembershipActive_WhenMembershipNotStarted_ReturnsFalse()
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2026, 11, 30));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .IsMembershipActive(membership);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(1, 31)]
    [InlineData(15, 17)]
    [InlineData(20, 12)]
    [InlineData(31, 1)]
    public void GetRemainingDays_WhenMembershipActive_ReturnsCorrectDays(
        int currentDay,
        int expectedDays)
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2026, 12, currentDay));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .GetRemainingDays(membership);

        // Assert
        Assert.Equal(expectedDays, result);
    }

    [Fact]
    public void GetRemainingDays_WhenMembershipExpired_ReturnsZero()
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2027, 1, 1));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .GetRemainingDays(membership);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void GetRemainingDays_WhenMembershipNotStarted_ReturnsFullDuration()
    {
        // Arrange
        _dateTimeProviderMock
            .Setup(x => x.Today)
            .Returns(new DateOnly(2026, 11, 20));

        var membership = new Membership(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        // Act
        var result = _membershipService
            .GetRemainingDays(membership);

        // Assert
        Assert.Equal(31, result);
    }

    [Fact]
    public void IsMembershipActive_WhenMembershipIsNull_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _membershipService.IsMembershipActive(null!));
    }

    [Fact]
    public void GetRemainingDays_WhenMembershipIsNull_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _membershipService.GetRemainingDays(null!));
    }
}