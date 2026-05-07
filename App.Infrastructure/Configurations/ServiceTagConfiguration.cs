using App.Domain;
using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class ServiceTagConfiguration : IEntityTypeConfiguration<ServiceTag>
{
    public void Configure(EntityTypeBuilder<ServiceTag> builder)
    {
        builder.ToTable("ServiceTags");

        // Composite primary key
        builder.HasKey(st => new { st.ServiceId, st.TagId });

        // Indexes for FK lookups
        builder.HasIndex(st => st.ServiceId);
        builder.HasIndex(st => st.TagId);

        // Relationship with Service
        builder.HasOne(st => st.Service)
            .WithMany(s => s.ServiceTags)
            .HasForeignKey(st => st.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship with Tag
        builder.HasOne(st => st.Tag)
            .WithMany(t => t.ServiceTags)
            .HasForeignKey(st => st.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
