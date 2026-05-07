using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services");

        builder.HasKey(s => s.Id);

        // Properties
        builder.Property(s => s.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(s => s.Price)
            .HasPrecision(18, 2)
            .IsRequired();;

        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        builder.Property(s => s.ImageUrl)
            .HasMaxLength(500)
            .HasDefaultValue("");

        // Indexes
        builder.HasIndex(s => s.ProviderId);
        builder.HasIndex(s => s.CategoryId);
        builder.HasIndex(s => s.IsActive);

        // Relationships

        // Service -> Category (many-to-one)
        builder.HasOne(s => s.Category)
            .WithMany(c => c.Services)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Service -> AppUser (Provider) - cascade delete when provider is deleted
        builder.HasOne(s => s.Provider)
            .WithMany()
            .HasForeignKey(s => s.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Service -> AvailabilitySlots (one-to-many)
        builder.HasMany(s => s.AvailabilitySlots)
            .WithOne(a => a.Service)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Service -> Bookings (one-to-many)
        builder.HasMany(s => s.Bookings)
            .WithOne(b => b.Service)
            .HasForeignKey(b => b.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Service -> Reviews (one-to-many)
        builder.HasMany(s => s.Reviews)
            .WithOne(r => r.Service)
            .HasForeignKey(r => r.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Service -> ServiceTags (one-to-many)
        builder.HasMany(s => s.ServiceTags)
            .WithOne(st => st.Service)
            .HasForeignKey(st => st.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(s => s.CurrencyId);
        builder.HasIndex(s => s.Price);
        builder.HasIndex(s => s.DurationMinutes);
    }
}
