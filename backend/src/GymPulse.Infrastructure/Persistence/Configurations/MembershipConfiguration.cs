
using GymPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymPulse.Infrastructure.Persistence.Configurations;

public class MembershipConfiguration
    : IEntityTypeConfiguration<Membership>
{
    public void Configure(
        EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("Memberships", table =>
        {
            table.HasCheckConstraint(
                "CK_Memberships_ValidDates",
                "[EndDate] >= [StartDate]");
        });

        builder.HasKey(membership => membership.Id);

        builder.Property(membership => membership.Id)
            .ValueGeneratedNever();

        builder.Property(membership => membership.StartDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(membership => membership.EndDate)
            .HasColumnType("date")
            .IsRequired();
    }
}
