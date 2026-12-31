
using GymPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymPulse.Infrastructure.Persistence.Configurations;

public class MemberConfiguration
    : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");

        builder.HasKey(member => member.Id);

        builder.Property(member => member.Id)
            .ValueGeneratedNever();

        builder.Property(member => member.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(member => member.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(member => member.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(member => member.Email)
            .IsUnique();

        builder.Property(member => member.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(member => member.DateOfBirth)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(member => member.CreatedAtUtc)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(member => member.IsActive)
            .IsRequired();
    }
}
