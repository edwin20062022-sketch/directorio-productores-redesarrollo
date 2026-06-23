using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class ProducerImageConfiguration : IEntityTypeConfiguration<ProducerImage>
{
    public void Configure(EntityTypeBuilder<ProducerImage> builder)
    {
        builder.ToTable("ProducerImages");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.AltText)
            .HasMaxLength(200);

        builder.Property(entity => entity.Caption)
            .HasMaxLength(500);

        builder.Property(entity => entity.DisplayOrder)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(entity => entity.IsPrimary)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(entity => new { entity.ProducerId, entity.DisplayOrder });

        builder.HasOne(entity => entity.Producer)
            .WithMany(producer => producer.Images)
            .HasForeignKey(entity => entity.ProducerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entity => entity.Asset)
            .WithMany()
            .HasForeignKey(entity => entity.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ConfigureAuditable();
    }
}