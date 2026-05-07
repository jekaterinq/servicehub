using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class AppRefreshTokenConfiguration : IEntityTypeConfiguration<AppRefreshToken>
{
    public void Configure(EntityTypeBuilder<AppRefreshToken> builder)
    {
        builder.ToTable("AppRefreshTokens");

        builder.HasKey(rt => rt.Id);

        // Properties
        builder.Property(rt => rt.RefreshToken)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(rt => rt.PreviousRefreshToken)
            .HasMaxLength(200);

        // Indexes
        builder.HasIndex(rt => rt.UserId);
        builder.HasIndex(rt => rt.Expiration);

        // Relationships

        // AppRefreshToken -> AppUser (many-to-one)
        builder.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
