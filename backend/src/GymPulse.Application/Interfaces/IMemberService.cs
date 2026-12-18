
using GymPulse.Application.DTOs;

namespace GymPulse.Application.Interfaces;

public interface IMemberService
{
    Task<MemberResponse> CreateAsync(CreateMemberRequest request,  CancellationToken cancellationToken = default);

    Task<MemberResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MemberResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
