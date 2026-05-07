using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");

        builder.HasKey(r => r.Id);

        // Properties
        builder.Property(r => r.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(2000)
            .IsRequired();

        // Indexes for new target-based approach
        builder.HasIndex(r => r.TargetType);
        builder.HasIndex(r => r.TargetId);
        builder.HasIndex(r => new { r.TargetType, r.TargetId });
        builder.HasIndex(r => r.ReportReasonId);
        builder.HasIndex(r => r.ReporterId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.CreatedAt);

        // Relationships

        // Report -> ReportReason (many-to-one, optional)
        builder.HasOne(r => r.ReportReason)
            .WithMany(rr => rr.Reports)
            .HasForeignKey(r => r.ReportReasonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Report -> AppUser (Reporter) (many-to-one)
        builder.HasOne(r => r.Reporter)
            .WithMany()
            .HasForeignKey(r => r.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
