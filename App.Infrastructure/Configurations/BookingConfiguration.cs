using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        // Properties
        builder.Property(b => b.TotalPrice)
            .HasPrecision(18, 2);

        builder.Property(b => b.Note)
            .HasMaxLength(1000)
            .HasDefaultValue("");

        // Indexes
        builder.HasIndex(b => b.ServiceId);
        builder.HasIndex(b => b.ClientId);
        builder.HasIndex(b => b.ProviderId);
        builder.HasIndex(b => b.AvailabilitySlotId);
        builder.HasIndex(b => b.ScheduledAt);
        builder.HasIndex(b => b.Status);

        // Relationships

        // Booking -> Service (many-to-one)
        builder.HasOne(b => b.Service)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => b.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> AppUser (Client) (many-to-one)
        builder.HasOne(b => b.Client)
            .WithMany()
            .HasForeignKey(b => b.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> AppUser (Provider) (many-to-one)
        builder.HasOne(b => b.Provider)
            .WithMany()
            .HasForeignKey(b => b.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> AvailabilitySlot (many-to-one, optional)
        builder.HasOne(b => b.AvailabilitySlot)
            .WithMany(a => a.Bookings)
            .HasForeignKey(b => b.AvailabilitySlotId)
            .OnDelete(DeleteBehavior.SetNull);

        // NOTE: Booking -> Report relationship exists in Report entity
        // but Booking does not have a Reports navigation property.
        // The FK is defined in ReportConfiguration.
    }
}
