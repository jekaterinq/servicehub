using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("Profiles");

        builder.HasKey(p => p.Id);

        // Properties
        builder.Property(p => p.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(400);

        builder.Property(p => p.BlockReason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(p => p.AppUserId)
            .IsUnique();

        builder.HasIndex(p => p.IsBlocked);

        // Relationships

        // Profile -> AppUser (one-to-one, required)
        builder.HasOne(p => p.AppUser)
            .WithOne(u => u.Profile)
            .HasForeignKey<Profile>(p => p.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
