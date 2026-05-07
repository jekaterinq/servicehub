using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);

        // Properties
        builder.Property(r => r.Rating)
            .IsRequired();

        builder.Property(r => r.Comment)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(r => r.ServiceId);
        builder.HasIndex(r => r.BookingId);
        builder.HasIndex(r => r.ClientId);
        builder.HasIndex(r => r.ProviderId);
        builder.HasIndex(r => r.CreatedAt);

        // Unique index: one review per service per client
        builder.HasIndex(r => new { r.ServiceId, r.ClientId })
            .IsUnique();

        // Relationships

        // Review -> Service (many-to-one)
        builder.HasOne(r => r.Service)
            .WithMany(s => s.Reviews)
            .HasForeignKey(r => r.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Review -> Booking (many-to-one, optional)
        builder.HasOne(r => r.Booking)
            .WithMany()
            .HasForeignKey(r => r.BookingId)
            .OnDelete(DeleteBehavior.SetNull);

        // Review -> AppUser (Client) (many-to-one)
        builder.HasOne(r => r.Client)
            .WithMany()
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Review -> AppUser (Provider) (many-to-one)
        builder.HasOne(r => r.Provider)
            .WithMany()
            .HasForeignKey(r => r.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
