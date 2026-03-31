using App.Domain;
using App.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.DAL.EF.Configurations;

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

        // Indexes
        builder.HasIndex(r => r.BookingId);
        builder.HasIndex(r => r.ReportReasonId);
        builder.HasIndex(r => r.ReporterId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.CreatedAt);

        // Relationships

        // Report -> Booking (many-to-one)
        builder.HasOne(r => r.Booking)
            .WithMany()
            .HasForeignKey(r => r.BookingId)
            .OnDelete(DeleteBehavior.Restrict);


        // Report -> ReportReason (many-to-one, optional)
        builder.HasOne(r => r.ReportReason)
            .WithMany(rr => rr.Reports)
            .HasForeignKey(r => r.ReportReasonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Report -> AppUser (Reporter) (many-to-one)
        // NOTE: This relationship requires Reporter navigation property in Report entity
        // If not present, this will cause a runtime error
        // Uncomment when entity is updated:
        // builder.HasOne(r => r.Reporter)
        //     .WithMany()
        //     .HasForeignKey(r => r.ReporterId)
        //     .OnDelete(DeleteBehavior.Restrict);
    }
}
