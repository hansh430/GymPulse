
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;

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
