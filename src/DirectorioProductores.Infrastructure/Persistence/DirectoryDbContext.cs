using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Infrastructure.Persistence;

public sealed class DirectoryCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public ICollection<DirectoryOffering> Offerings { get; set; } = [];
}

public sealed class DirectoryProducer
{
    public int Id { get; set; }
    public string GivenName { get; set; } = string.Empty;
    public string PaternalSurname { get; set; } = string.Empty;
    public string MaternalSurname { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string NameKey { get; set; } = string.Empty;
    public ICollection<DirectoryOffering> Offerings { get; set; } = [];
}

public sealed class DirectoryOffering
{
    public int Id { get; set; }
    public int ProducerId { get; set; }
    public DirectoryProducer Producer { get; set; } = null!;
    public int CategoryId { get; set; }
    public DirectoryCategory Category { get; set; } = null!;
    public int SourceRow { get; set; }
    public string Products { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string ProductDescription { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? SocialPage { get; set; }
}

public sealed class DirectoryDbContext(DbContextOptions<DirectoryDbContext> options) : DbContext(options)
{
    public DbSet<DirectoryCategory> Categories => Set<DirectoryCategory>();
    public DbSet<DirectoryProducer> Producers => Set<DirectoryProducer>();
    public DbSet<DirectoryOffering> Offerings => Set<DirectoryOffering>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DirectoryCategory>(entity =>
        {
            entity.ToTable("DirectoryCategories");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Slug).HasMaxLength(120).IsRequired();
            entity.HasIndex(item => item.Slug).IsUnique();
        });
        modelBuilder.Entity<DirectoryProducer>(entity =>
        {
            entity.ToTable("DirectoryProducers");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.GivenName).HasMaxLength(200).IsRequired();
            entity.Property(item => item.PaternalSurname).HasMaxLength(200).IsRequired();
            entity.Property(item => item.MaternalSurname).HasMaxLength(200).IsRequired();
            entity.Property(item => item.FullName).HasMaxLength(450).IsRequired();
            entity.Property(item => item.NameKey).HasMaxLength(450).IsRequired();
            entity.HasIndex(item => item.NameKey).IsUnique();
        });
        modelBuilder.Entity<DirectoryOffering>(entity =>
        {
            entity.ToTable("DirectoryOfferings");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Products).IsRequired();
            entity.Property(item => item.Brand).HasMaxLength(300);
            entity.Property(item => item.ProductDescription).IsRequired();
            entity.Property(item => item.ContactNumber).HasMaxLength(100);
            entity.Property(item => item.Email).HasMaxLength(254);
            entity.HasIndex(item => item.SourceRow).IsUnique();
            entity.HasOne(item => item.Producer).WithMany(item => item.Offerings).HasForeignKey(item => item.ProducerId);
            entity.HasOne(item => item.Category).WithMany(item => item.Offerings).HasForeignKey(item => item.CategoryId);
        });
    }
}
