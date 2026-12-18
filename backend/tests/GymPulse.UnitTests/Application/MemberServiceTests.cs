
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using GymPulse.Application.Services;
using GymPulse.Domain.Entities;
using Moq;
using Xunit;

namespace GymPulse.UnitTests.Application;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _repositoryMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly MemberService _memberService;

    private static readonly DateTime FixedUtcNow =
        new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    public MemberServiceTests()
    {
        _repositoryMock = new Mock<IMemberRepository>();

        _dateTimeProviderMock =
            new Mock<IDateTimeProvider>();

        _dateTimeProviderMock
            .Setup(provider => provider.UtcNow)
            .Returns(FixedUtcNow);

        _memberService = new MemberService(
            _repositoryMock.Object,
            _dateTimeProviderMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ShouldCreateMember()
    {
        // Arrange
        var request = CreateValidRequest();

        _repositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                "rahul@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _memberService.CreateAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Rahul", result.FirstName);
        Assert.Equal("Sharma", result.LastName);
        Assert.Equal("rahul@example.com", result.Email);
        Assert.Equal("9876543210", result.PhoneNumber);
        Assert.Equal(request.DateOfBirth!.Value, result.DateOfBirth);
        Assert.Equal(FixedUtcNow, result.CreatedAtUtc);
        Assert.True(result.IsActive);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<Member>(member =>
                    member.Id == result.Id &&
                    member.Email == result.Email),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task CreateAsync_DuplicateEmail_ShouldThrowException()
    {
        // Arrange
        var request = CreateValidRequest();

        _repositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                "rahul@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateMemberException>(
            () => _memberService.CreateAsync(request));

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task CreateAsync_ShouldNormalizeEmailBeforeChecking()
    {
        // Arrange
        var request = CreateValidRequest();
        request.Email = " RAHUL@EXAMPLE.COM ";

        _repositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                "rahul@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _memberService.CreateAsync(request);

        // Assert
        Assert.Equal("rahul@example.com", result.Email);

        _repositoryMock.Verify(
            repository => repository.ExistsByEmailAsync(
                "rahul@example.com",
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task CreateAsync_MissingDateOfBirth_ShouldThrowException()
    {
        // Arrange
        var request = CreateValidRequest();
        request.DateOfBirth = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _memberService.CreateAsync(request));

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task CreateAsync_FutureDateOfBirth_ShouldThrowException()
    {
        // Arrange
        var request = CreateValidRequest();

        request.DateOfBirth =
            DateOnly.FromDateTime(FixedUtcNow).AddDays(1);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _memberService.CreateAsync(request));

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task CreateAsync_RepositoryDuplicateException_ShouldPropagate()
    {
        // Arrange
        var request = CreateValidRequest();

        _repositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<Member>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DuplicateMemberException());

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateMemberException>(
            () => _memberService.CreateAsync(request));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingMember_ShouldReturnMember()
    {
        // Arrange
        var member = CreateMember();

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        // Act
        var result = await _memberService.GetByIdAsync(member.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(member.Id, result!.Id);
        Assert.Equal(member.FirstName, result.FirstName);
        Assert.Equal(member.Email, result.Email);

        _repositoryMock.Verify(
            repository => repository.GetByIdAsync(
                member.Id,
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingMember_ShouldReturnNull()
    {
        // Arrange
        var memberId = Guid.NewGuid();

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(
                memberId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        // Act
        var result = await _memberService.GetByIdAsync(memberId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ExistingMembers_ShouldReturnMembers()
    {
        // Arrange
        var firstMember = CreateMember();

        var secondMember = new Member(
            "Amit",
            "Verma",
            "amit@example.com",
            "9876543211",
            new DateOnly(1997, 8, 10),
            FixedUtcNow);

        IReadOnlyList<Member> members =
            new List<Member>
            {
                firstMember,
                secondMember
            };

        _repositoryMock
            .Setup(repository => repository.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(members);

        // Act
        var result = await _memberService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(firstMember.Id, result[0].Id);
        Assert.Equal(secondMember.Id, result[1].Id);
    }

    [Fact]
    public async Task GetAllAsync_NoMembers_ShouldReturnEmptyList()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Member>());

        // Act
        var result = await _memberService.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldForwardCancellationToken()
    {
        // Arrange
        var request = CreateValidRequest();

        using var cancellationTokenSource =
            new CancellationTokenSource();

        var token = cancellationTokenSource.Token;

        _repositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                It.IsAny<string>(),
                token))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<Member>(),
                token))
            .Returns(Task.CompletedTask);

        // Act
        await _memberService.CreateAsync(request, token);

        // Assert
        _repositoryMock.Verify(
            repository => repository.ExistsByEmailAsync(
                "rahul@example.com",
                token),
            Times.Once());

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<Member>(),
                token),
            Times.Once());
    }

    private static CreateMemberRequest CreateValidRequest()
    {
        return new CreateMemberRequest
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            PhoneNumber = "9876543210",
            DateOfBirth = new DateOnly(1998, 5, 15)
        };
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
