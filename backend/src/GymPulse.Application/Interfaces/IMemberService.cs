
using GymPulse.Application.DTOs;
using GymPulse.Application.Common;

namespace GymPulse.Application.Interfaces;

public interface IMemberService
{
    Task<MemberResponse> CreateAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<MemberResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MemberResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<MemberResponse> UpdateAsync(
        Guid id,
        UpdateMemberRequest request,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<MemberResponse>> GetPagedAsync(MemberQueryParameters parameters, CancellationToken cancellationToken = default);
}
