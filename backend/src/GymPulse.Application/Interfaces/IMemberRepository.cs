
using GymPulse.Domain.Entities;

namespace GymPulse.Application.Interfaces;

public interface IMemberRepository
{
    Task AddAsync( Member member,CancellationToken cancellationToken = default);

    Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
}
