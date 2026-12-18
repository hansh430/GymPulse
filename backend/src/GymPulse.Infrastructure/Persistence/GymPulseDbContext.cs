
using GymPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymPulse.Infrastructure.Persistence;

public class GymPulseDbContext : DbContext
{
    public GymPulseDbContext(
        DbContextOptions<GymPulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Membership> Memberships => Set<Membership>();

    public DbSet<Member> Members => Set<Member>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GymPulseDbContext).Assembly);
    }
}
