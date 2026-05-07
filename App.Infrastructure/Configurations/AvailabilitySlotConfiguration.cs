using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("AvailabilitySlots");

        builder.HasKey(a => a.Id);

        // Properties
        builder.Property(a => a.IsAvailable)
            .HasDefaultValue(true);

        builder.Property(a => a.Notes)
            .HasMaxLength(200);

        // Indexes
        builder.HasIndex(a => a.ServiceId);
        builder.HasIndex(a => a.ProviderId);
        builder.HasIndex(a => a.StartTime);
        builder.HasIndex(a => a.EndTime);

        // Relationships

        // AvailabilitySlot -> Service (many-to-one)
        builder.HasOne(a => a.Service)
            .WithMany(s => s.AvailabilitySlots)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // AvailabilitySlot -> AppUser (Provider) (many-to-one)
        builder.HasOne(a => a.Provider)
            .WithMany()
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        // AvailabilitySlot -> Booking (one-to-many)
        builder.HasMany(a => a.Bookings)
            .WithOne(b => b.AvailabilitySlot)
            .HasForeignKey(b => b.AvailabilitySlotId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
