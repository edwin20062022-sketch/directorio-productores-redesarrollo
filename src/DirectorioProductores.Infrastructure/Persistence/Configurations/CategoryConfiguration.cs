using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(entity => entity.Slug)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(entity => entity.Description)
            .HasMaxLength(1000);

        builder.HasIndex(entity => entity.Slug)
            .IsUnique();

        builder.HasMany(entity => entity.Aliases)
            .WithOne(alias => alias.Category)
            .HasForeignKey(alias => alias.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(entity => entity.Producers)
            .WithOne(producer => producer.Category)
            .HasForeignKey(producer => producer.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ConfigureAuditable();
    }
}