
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;
using GymPulse.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using GymPulse.Application.Common;
using GymPulse.Application.DTOs;

namespace GymPulse.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymPulseDbContext _context;

    public MemberRepository(GymPulseDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Member member,
        CancellationToken cancellationToken = default)
    {
        await _context.Members.AddAsync(
            member,
            cancellationToken);

        await SaveChangesAsync(cancellationToken);
    }

    public async Task<Member?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(
                member => member.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AsNoTracking()
            .OrderByDescending(member => member.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AnyAsync(
                member => member.Email == email,
                cancellationToken);
    }

    public async Task<Member?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AsTracking()
            .FirstOrDefaultAsync(
                member => member.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailForOtherMemberAsync(
        string email,
        Guid memberId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Members
            .AnyAsync(
                member => member.Email == email &&
                          member.Id != memberId,
                cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException
                  && (sqlException.Number == 2601 ||
                      sqlException.Number == 2627)
                  && sqlException.Message.Contains(
                      "IX_Members_Email",
                      StringComparison.OrdinalIgnoreCase))
        {
            foreach (var entry in exception.Entries)
            {
                if (entry.Entity is Member)
                {
                    entry.State = EntityState.Detached;
                }
            }

            throw new DuplicateMemberException();
        }
    }


    public async Task<PagedResponse<Member>> GetPagedAsync(MemberQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        // Step 1: Initialize the query
        IQueryable<Member> query = _context.Members
            .AsNoTracking();

        // Step 2: Apply searching
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();

            query = query.Where(member =>
                member.FirstName.Contains(search) ||
                member.LastName.Contains(search) ||
                member.Email.Contains(search) ||
                member.PhoneNumber.Contains(search));
        }

        // Step 3: Apply status filtering
        if (parameters.IsActive.HasValue)
        {
            query = query.Where(member =>
                member.IsActive == parameters.IsActive.Value);
        }

        // Step 4: Count matching records
        var totalCount = await query.CountAsync(
            cancellationToken);

        // Step 5: Apply sorting
        IOrderedQueryable<Member> orderedQuery =
            parameters.SortBy switch
            {
                "firstName" => parameters.SortDescending
                    ? query.OrderByDescending(m => m.FirstName)
                    : query.OrderBy(m => m.FirstName),

                "lastName" => parameters.SortDescending
                    ? query.OrderByDescending(m => m.LastName)
                    : query.OrderBy(m => m.LastName),

                "email" => parameters.SortDescending
                    ? query.OrderByDescending(m => m.Email)
                    : query.OrderBy(m => m.Email),

                _ => parameters.SortDescending
                    ? query.OrderByDescending(m => m.CreatedAtUtc)
                    : query.OrderBy(m => m.CreatedAtUtc)
            };

        // Step 6: Ensure deterministic sorting
        orderedQuery = orderedQuery.ThenBy(m => m.Id);

        // Step 7: Apply pagination
        var skip = (parameters.PageNumber - 1)
                   * parameters.PageSize;

        var members = await orderedQuery
            .Skip(skip)
            .Take(parameters.PageSize)
            .ToListAsync(cancellationToken);

        // Step 8: Return paginated result
        return new PagedResponse<Member>(
            members,
            totalCount,
            parameters.PageNumber,
            parameters.PageSize);
    }

}
