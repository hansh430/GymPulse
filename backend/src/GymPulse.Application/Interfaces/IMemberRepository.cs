
using GymPulse.Domain.Entities;
using GymPulse.Application.Common;
using GymPulse.Application.DTOs;

namespace GymPulse.Application.Interfaces;


public interface IMemberRepository
{
    Task AddAsync(
        Member member,
        CancellationToken cancellationToken = default);

    Task<Member?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Member>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<Member?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailForOtherMemberAsync(
        string email,
        Guid memberId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task<PagedResponse<Member>> GetPagedAsync( MemberQueryParameters parameters,CancellationToken cancellationToken = default);
}
