
using GymPulse.Application.Common;
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using GymPulse.Application.Services;
using GymPulse.Domain.Entities;
using Moq;
using System.ComponentModel.DataAnnotations;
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


    [Fact]
    public async Task UpdateAsync_WithValidRequest_ShouldUpdateMember()
    {
        // Arrange
        var member = CreateMember();
        var request = CreateUpdateRequest();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.ExistsByEmailForOtherMemberAsync(
                request.Email,
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _memberService.UpdateAsync(
            member.Id,
            request);

        // Assert
        Assert.Equal(member.Id, result.Id);
        Assert.Equal("Rohit", result.FirstName);
        Assert.Equal("rohit@example.com", result.Email);

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Fact]
    public async Task UpdateAsync_WhenMemberNotFound_ShouldThrowException()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var request = CreateUpdateRequest();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                memberId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        // Act and Assert
        await Assert.ThrowsAsync<MemberNotFoundException>(
            () => _memberService.UpdateAsync(memberId, request));

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateEmail_ShouldThrowException()
    {
        // Arrange
        var member = CreateMember();
        var request = CreateUpdateRequest();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.ExistsByEmailForOtherMemberAsync(
                request.Email,
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act and Assert
        await Assert.ThrowsAsync<DuplicateMemberException>(
            () => _memberService.UpdateAsync(member.Id, request));

        Assert.Equal("rahul@example.com", member.Email);

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithSameEmail_ShouldSucceed()
    {
        // Arrange
        var member = CreateMember();
        var request = CreateUpdateRequest();

        request.Email = member.Email;

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.ExistsByEmailForOtherMemberAsync(
                member.Email,
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _memberService.UpdateAsync(
            member.Id,
            request);

        // Assert
        Assert.Equal("rahul@example.com", result.Email);
        Assert.Equal("Rohit", result.FirstName);

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_WithExistingMember_ShouldDeactivateMember()
    {
        // Arrange
        var member = CreateMember();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _memberService.DeactivateAsync(member.Id);

        // Assert
        Assert.False(member.IsActive);

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_WithInactiveMember_ShouldActivateMember()
    {
        // Arrange
        var member = CreateMember();
        member.Deactivate();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _memberService.ActivateAsync(member.Id);

        // Assert
        Assert.True(member.IsActive);

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_WhenMemberNotFound_ShouldThrowException()
    {
        // Arrange
        var memberId = Guid.NewGuid();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                memberId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        // Act and Assert
        await Assert.ThrowsAsync<MemberNotFoundException>(
            () => _memberService.DeactivateAsync(memberId));

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }


    [Fact]
    public async Task ActivateAsync_WhenMemberNotFound_ShouldThrowException()
    {
        // Arrange
        var memberId = Guid.NewGuid();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                memberId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        // Act and Assert
        await Assert.ThrowsAsync<MemberNotFoundException>(
            () => _memberService.ActivateAsync(memberId));

        _repositoryMock.Verify(
            repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeactivateAsync_WhenAlreadyInactive_ShouldRemainInactive()
    {
        // Arrange
        var member = CreateMember();
        member.Deactivate();

        _repositoryMock
            .Setup(repo => repo.GetByIdForUpdateAsync(
                member.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        _repositoryMock
            .Setup(repo => repo.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _memberService.DeactivateAsync(member.Id);

        // Assert
        Assert.False(member.IsActive);
    }


    [Fact]
    public async Task GetPagedAsync_ShouldReturnMappedMembersAndMetadata()
    {
        // Arrange
        var member = CreateMember();

        var parameters = new MemberQueryParameters
        {
            PageNumber = 2,
            PageSize = 10
        };

        var repositoryResult = new PagedResponse<Member>(
            new List<Member> { member },
            totalCount: 11,
            pageNumber: 2,
            pageSize: 10);

        _repositoryMock
            .Setup(repo => repo.GetPagedAsync(
                parameters,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(repositoryResult);

        // Act
        var result = await _memberService.GetPagedAsync(parameters);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(member.Id, result.Items[0].Id);
        Assert.Equal(member.FirstName, result.Items[0].FirstName);

        Assert.Equal(11, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(2, result.TotalPages);

        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetPagedAsync_WhenNoMembersFound_ShouldReturnEmptyItems()
    {
        // Arrange
        var parameters = new MemberQueryParameters
        {
            Search = "nonexistent"
        };

        var repositoryResult = new PagedResponse<Member>(
            Array.Empty<Member>(),
            totalCount: 0,
            pageNumber: 1,
            pageSize: 10);

        _repositoryMock
            .Setup(repo => repo.GetPagedAsync(
                parameters,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(repositoryResult);

        // Act
        var result = await _memberService.GetPagedAsync(parameters);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public async Task GetPagedAsync_WithInvalidPageSize_ShouldThrowException()
    {
        // Arrange
        var parameters = new MemberQueryParameters
        {
            PageSize = 101
        };

        // Act and Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _memberService.GetPagedAsync(parameters));

        _repositoryMock.Verify(
            repo => repo.GetPagedAsync(
                It.IsAny<MemberQueryParameters>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldForwardQueryParameters()
    {
        // Arrange
        var parameters = new MemberQueryParameters
        {
            Search = "rahul",
            IsActive = true,
            SortBy = "firstName",
            SortDescending = false,
            PageNumber = 1,
            PageSize = 5
        };

        _repositoryMock
            .Setup(repo => repo.GetPagedAsync(
                It.IsAny<MemberQueryParameters>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResponse<Member>(
                Array.Empty<Member>(), 0, 1, 5));

        // Act
        await _memberService.GetPagedAsync(parameters);

        // Assert
        _repositoryMock.Verify(
            repo => repo.GetPagedAsync(
                It.Is<MemberQueryParameters>(p =>
                    p.Search == "rahul" &&
                    p.IsActive == true &&
                    p.SortBy == "firstName" &&
                    !p.SortDescending &&
                    p.PageNumber == 1 &&
                    p.PageSize == 5),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldForwardCancellationToken()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;
        var parameters = new MemberQueryParameters();

        _repositoryMock
            .Setup(repo => repo.GetPagedAsync(
                parameters,
                token))
            .ReturnsAsync(new PagedResponse<Member>(
                Array.Empty<Member>(), 0, 1, 10));

        // Act
        await _memberService.GetPagedAsync(parameters, token);

        // Assert
        _repositoryMock.Verify(
            repo => repo.GetPagedAsync(parameters, token),
            Times.Once);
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

    private static UpdateMemberRequest CreateUpdateRequest()
    {
        return new UpdateMemberRequest
        {
            FirstName = "Rohit",
            LastName = "Sharma",
            Email = "rohit@example.com",
            PhoneNumber = "9876543211",
            DateOfBirth = new DateOnly(1998, 5, 15)
        };
    }
}
