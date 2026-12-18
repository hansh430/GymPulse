
using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;
using GymPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using GymPulse.Application.Exceptions;
using Microsoft.Data.SqlClient;

namespace GymPulse.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymPulseDbContext _context;

    public MemberRepository(GymPulseDbContext context)
    {
        _context = context;
    }


    public async Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        await _context.Members.AddAsync(
            member,
            cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException
                  && (sqlException.Number == 2601 ||
                      sqlException.Number == 2627)
                  && sqlException.Message.Contains(
                      "IX_Members_Email",
                      StringComparison.OrdinalIgnoreCase))
        {
            _context.Entry(member).State = EntityState.Detached;

            throw new DuplicateMemberException();
        }
    }


    public async Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Members.AsNoTracking().FirstOrDefaultAsync(
                member => member.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AsNoTracking()
            .OrderByDescending(member => member.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email,CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AnyAsync(
                member => member.Email == email,
                cancellationToken);
    }
}
