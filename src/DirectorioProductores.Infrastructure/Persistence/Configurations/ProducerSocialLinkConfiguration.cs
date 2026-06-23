using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class ProducerSocialLinkConfiguration : IEntityTypeConfiguration<ProducerSocialLink>
{
    public void Configure(EntityTypeBuilder<ProducerSocialLink> builder)
    {
        builder.ToTable("ProducerSocialLinks");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Platform)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(entity => entity.Url)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(entity => entity.Handle)
            .HasMaxLength(100);

        builder.Property(entity => entity.DisplayOrder)
            .HasDefaultValue(0)
            .IsRequired();

        builder.HasIndex(entity => new { entity.ProducerId, entity.Platform })
            .IsUnique();

        builder.ConfigureAuditable();
    }
}