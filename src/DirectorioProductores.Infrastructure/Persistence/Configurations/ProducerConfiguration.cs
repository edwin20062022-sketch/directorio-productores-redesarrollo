using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class ProducerConfiguration : IEntityTypeConfiguration<Producer>
{
    public void Configure(EntityTypeBuilder<Producer> builder)
    {
        builder.ToTable("Producers");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.LegacyId)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(entity => entity.LegacyId)
            .IsUnique();

        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(entity => entity.Brand)
            .HasMaxLength(200);

        builder.Property(entity => entity.Products)
            .HasMaxLength(1000);

        builder.Property(entity => entity.ShortDescription)
            .HasMaxLength(2000);

        builder.Property(entity => entity.LongDescription)
            .HasMaxLength(8000);

        builder.Property(entity => entity.Municipality)
            .HasMaxLength(200);

        builder.Property(entity => entity.PhonePublic)
            .HasMaxLength(50);

        builder.Property(entity => entity.EmailPublic)
            .HasMaxLength(254);

        builder.Property(entity => entity.WebsiteUrl)
            .HasMaxLength(500);

        builder.Property(entity => entity.Whatsapp)
            .HasMaxLength(50);

        builder.Property(entity => entity.DisplayOrder)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(entity => entity.Description)
            .HasMaxLength(4000);

        builder.HasIndex(entity => entity.CategoryId);
        builder.HasIndex(entity => new { entity.CategoryId, entity.DisplayOrder });

        builder.HasOne(entity => entity.Category)
            .WithMany(category => category.Producers)
            .HasForeignKey(entity => entity.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(entity => entity.Images)
            .WithOne(image => image.Producer)
            .HasForeignKey(image => image.ProducerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(entity => entity.SocialLinks)
            .WithOne(link => link.Producer)
            .HasForeignKey(link => link.ProducerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(entity => entity.ExternalLinks)
            .WithOne(link => link.Producer)
            .HasForeignKey(link => link.ProducerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ConfigureAuditable();
    }
}