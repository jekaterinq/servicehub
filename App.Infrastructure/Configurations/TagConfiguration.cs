using App.Domain;
using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("Tags");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .HasMaxLength(50)
            .IsRequired();

        // Unique index on Tag.Title
        builder.HasIndex(t => t.Title)
            .IsUnique();
    }
}
