
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;
using GymPulse.Application.Common;
using System.ComponentModel.DataAnnotations;

namespace GymPulse.Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public MemberService(IMemberRepository memberRepository, IDateTimeProvider dateTimeProvider)
    {
        _memberRepository = memberRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<MemberResponse> CreateAsync(CreateMemberRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!request.DateOfBirth.HasValue)
        {
            throw new ArgumentException(
                "Date of birth is required.");
        }

        var member = new Member(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.DateOfBirth.Value,
            _dateTimeProvider.UtcNow);

        var emailExists =
            await _memberRepository.ExistsByEmailAsync(
                member.Email,
                cancellationToken);

        if (emailExists)
        {
            throw new DuplicateMemberException();
        }

        await _memberRepository.AddAsync(
            member,
            cancellationToken);

        return MapToResponse(member);
    }

    public async Task<MemberResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member =
            await _memberRepository.GetByIdAsync(
                id,
                cancellationToken);

        return member is null
            ? null
            : MapToResponse(member);
    }

    public async Task<IReadOnlyList<MemberResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var members =
            await _memberRepository.GetAllAsync(
                cancellationToken);

        return members
            .Select(MapToResponse)
            .ToList();
    }


    public async Task<MemberResponse> UpdateAsync(Guid id, UpdateMemberRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!request.DateOfBirth.HasValue)
        {
            throw new ArgumentException(
                "Date of birth is required.");
        }

        var member =
            await _memberRepository.GetByIdForUpdateAsync(
                id,
                cancellationToken);

        if (member is null)
        {
            throw new MemberNotFoundException(id);
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);

        var normalizedEmail =
            request.Email.Trim().ToLowerInvariant();

        var emailExists =
            await _memberRepository
                .ExistsByEmailForOtherMemberAsync(
                    normalizedEmail,
                    id,
                    cancellationToken);

        if (emailExists)
        {
            throw new DuplicateMemberException();
        }

        member.UpdateDetails(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.DateOfBirth.Value,
            DateOnly.FromDateTime(_dateTimeProvider.UtcNow));

        await _memberRepository.SaveChangesAsync(
            cancellationToken);

        return MapToResponse(member);
    }



    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member =
            await _memberRepository.GetByIdForUpdateAsync(
                id,
                cancellationToken);

        if (member is null)
        {
            throw new MemberNotFoundException(id);
        }

        member.Deactivate();

        await _memberRepository.SaveChangesAsync(
            cancellationToken);
    }


    public async Task ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member =
            await _memberRepository.GetByIdForUpdateAsync(
                id,
                cancellationToken);

        if (member is null)
        {
            throw new MemberNotFoundException(id);
        }

        member.Activate();

        await _memberRepository.SaveChangesAsync(
            cancellationToken);
    }


    public async Task<PagedResponse<MemberResponse>> GetPagedAsync( MemberQueryParameters parameters,  CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        Validator.ValidateObject(
            parameters,
            new ValidationContext(parameters),
            validateAllProperties: true);

        var result = await _memberRepository.GetPagedAsync( parameters, cancellationToken);

        var members = result.Items
            .Select(MapToResponse)
            .ToList();

        return new PagedResponse<MemberResponse>(
            members,
            result.TotalCount,
            result.PageNumber,
            result.PageSize);
    }


    private static MemberResponse MapToResponse(Member member)
    {
        return new MemberResponse
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            CreatedAtUtc = member.CreatedAtUtc,
            IsActive = member.IsActive
        };
    }
}
