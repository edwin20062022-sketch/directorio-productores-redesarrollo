using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class ProducerExternalLinkConfiguration : IEntityTypeConfiguration<ProducerExternalLink>
{
    public void Configure(EntityTypeBuilder<ProducerExternalLink> builder)
    {
        builder.ToTable("ProducerExternalLinks");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Label)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(entity => entity.Url)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(entity => entity.DisplayOrder)
            .HasDefaultValue(0)
            .IsRequired();

        builder.HasIndex(entity => new { entity.ProducerId, entity.DisplayOrder });

        builder.ConfigureAuditable();
    }
}