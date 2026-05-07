using App.Domain;
using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ReportReasonConfiguration : IEntityTypeConfiguration<ReportReason>
{
    public void Configure(EntityTypeBuilder<ReportReason> builder)
    {
        builder.ToTable("ReportReasons");

        builder.HasKey(rr => rr.Id);

        // Properties
        builder.Property(rr => rr.Name)
            .IsRequired();

        builder.Property(rr => rr.Description)
            .IsRequired();

        builder.Property(rr => rr.IsActive)
            .HasDefaultValue(true);

        // Indexes
        builder.HasIndex(rr => rr.IsActive);

        // Relationships
        builder.HasMany(rr => rr.Reports)
            .WithOne(r => r.ReportReason)
            .HasForeignKey(r => r.ReportReasonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
