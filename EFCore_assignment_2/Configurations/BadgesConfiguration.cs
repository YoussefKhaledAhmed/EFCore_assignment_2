using EFCore_assignment_2.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore_assignment_2.Configurations;

internal class BadgesConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Badge> builder)
    {
        builder.Property(b => b.Tier)
               .HasConversion<string>();

        builder.HasKey(b => b.BadgeNumber);

        builder.HasOne(b => b.Attendee)
               .WithOne(a => a.Badge)
               .HasForeignKey<Badge>(b => b.AttendeeId);
    }
}
