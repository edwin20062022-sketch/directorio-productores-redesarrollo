using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("Assets");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.RelativePath)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasIndex(entity => entity.RelativePath)
            .IsUnique();

        builder.Property(entity => entity.FileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(entity => entity.AssetKind)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(entity => entity.ContentType)
            .HasMaxLength(100);

        builder.Property(entity => entity.AltText)
            .HasMaxLength(200);

        builder.Property(entity => entity.Title)
            .HasMaxLength(200);

        builder.ConfigureAuditable();
    }
}