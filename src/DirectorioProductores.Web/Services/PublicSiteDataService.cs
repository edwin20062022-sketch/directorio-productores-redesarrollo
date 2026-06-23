using System.Globalization;
using DirectorioProductores.Domain.Entities;
using DirectorioProductores.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Web.Services;

public sealed class PublicSiteDataService(ApplicationDbContext dbContext)
{
    private static readonly IReadOnlyList<VisualCategoryDefinition> FallbackCategories =
    [
        new("bebidas-artesanales", "BEBIDAS ARTESANALES", "/media/assets/categorias-home/bebidas-artesanales.jpg", "/media/assets/banners-categorías/bebidas-artesanales.png", "theme-blue", "/media/assets/banners-categorías/bebidas-artesanales.png", ["SOTOL ARTESANAL", "CREMA DE SOTOL", "CREMAS DE COÑAC", "VINO DE MIEL", "VINO", "VINAGRE DE MANZANA", "SIDRA ARTESANAL"]),
        new("carnicos-embutidos", "CÁRNICOS Y EMBUTIDOS", "/media/assets/categorias-home/carnicos-embutidos.jpg", "/media/assets/banners-categorías/carnicos-embutidos.png", "theme-pink", "/media/assets/banners-categorías/carnicos-embutidos.png", ["CARNE SECA", "CHORIZO", "SALCHICHA", "CECINA"]),
        new("lacteos-derivados", "LÁCTEOS Y DERIVADOS", "/media/assets/categorias-home/lacteos-derivados.jpg", "/media/assets/banners-categorías/lacteos-derivados.png", "theme-purple", "/media/assets/banners-categorías/lacteos-derivados.png", ["QUESO", "CREMA", "YOGURT", "MANTEQUILLA"]),
        new("frutos-secos-nueces", "FRUTOS SECOS, NUECES Y DERIVADOS", "/media/assets/categorias-home/frutos-secos-nueces.jpg", "/media/assets/banners-categorías/frutos-secos-nueces.png", "theme-pink", "/media/assets/banners-categorías/frutos-secos-nueces.png", ["NUEZ", "PACANA", "FRUTAS SECAS"]),
        new("miel-colmena", "MIEL Y PRODUCTOS DE COLMENA", "/media/assets/categorias-home/miel-colmena.jpg", "/media/assets/banners-categorías/miel-colmena.png", "theme-purple", "/media/assets/banners-categorías/miel-colmena.png", ["MIEL", "PROPÓLEO", "POLEN", "JARABES"]),
        new("conservas-dulceria", "CONSERVAS, ENVASADOS Y DULCERÍA REGIONAL", "/media/assets/categorias-home/conservas-dulceria.jpg", "/media/assets/banners-categorías/conservas-dulceria.png", "theme-yellow", "/media/assets/banners-categorías/conservas-dulceria.png", ["CONSERVAS", "DULCES", "MERMELADAS"]),
        new("panaderia-reposteria", "PANADERÍA Y REPOSTERÍA", "/media/assets/categorias-home/panaderia-reposteria.jpg", "/media/assets/banners-categorías/panaderia-reposteria.png", "theme-yellow", "/media/assets/banners-categorías/panaderia-reposteria.png", ["PAN", "PASTELES", "GALLETAS", "REPOSTERÍA"]),
        new("salsas-condimentos", "SALSAS Y CONDIMENTOS", "/media/assets/categorias-home/salsas-condimentos.jpg", "/media/assets/banners-categorías/salsas-condimentos.png", "theme-blue", "/media/assets/banners-categorías/salsas-condimentos.png", ["SALSA MACHA", "SALSAS", "CONDIMENTOS", "ADEREZOS"]),
        new("productos-naturales-belleza", "PRODUCTOS NATURALES Y DE BELLEZA", "/media/assets/categorias-home/productos-naturales-belleza.jpg", "/media/assets/banners-categorías/productos-naturales-belleza.png", "theme-pink", "/media/assets/banners-categorías/productos-naturales-belleza.png", ["JABONES", "CREMAS", "ACEITES", "COSMÉTICA"]),
        new("artesanias-accesorios", "ARTESANÍAS Y ACCESORIOS REGIONALES", "/media/assets/categorias-home/artesanias-accesorios.png", "/media/assets/banners-categorías/artesanias-accesorios.png", "theme-purple", "/media/assets/banners-categorías/artesanias-accesorios.png", ["ARTESANÍAS", "ACCESORIOS", "REGIONAL"]),
        new("harinas-polvos-granos", "HARINAS, POLVOS Y GRANOS", "/media/assets/categorias-home/harinas-polvos-granos.jpg", "/media/assets/banners-categorías/harinas-polvos-granos.png", "theme-yellow", "/media/assets/banners-categorías/harinas-polvos-granos.png", ["HARINAS", "GRANOS", "SEMILLAS"]),
        new("otros-productos-servicios", "OTROS PRODUCTOS Y SERVICIOS", "/media/assets/categorias-home/otros-productos-servicios.jpg", "/media/assets/banners-categorías/otros-productos-servicios.png", "theme-blue", "/media/assets/banners-categorías/otros-productos-servicios.png", ["PRODUCTOS", "SERVICIOS", "OTROS"])
    ];

    private static readonly IReadOnlyList<VisualCtaDefinition> Ctas =
    [
        new("ENCUENTRA PROVEEDORES LOCALES", "/proveedores", "/media/assets/cta/encuentra-proveedores-locales.png", "cta-blue"),
        new("ÚNETE A LA RED CONSUME AGRO", "#", "/media/assets/cta/unete-red-consume-agro.png", "cta-purple"),
        new("CONTÁCTANOS", "#", "/media/assets/cta/contactanos.png", "cta-gray")
    ];

    public async Task<HomePageViewModel> GetHomeAsync()
    {
        List<VisualCategoryDefinition> categories;

        try
        {
            categories = await LoadVisibleCategoriesAsync();
        }
        catch
        {
            categories = FallbackCategories.ToList();
        }

        return new HomePageViewModel
        {
            BannerImagePath = "/media/assets/banner-home/banner-home-red-consume-agro.jpg",
            Ctas = Ctas.ToList(),
            Categories = categories.Select(MapCategoryCard).ToList()
        };
    }

    public async Task<ProveedoresPageViewModel> GetProveedoresAsync()
    {
        List<ProducerListRowViewModel> rows;

        try
        {
            rows = await dbContext.Producers
                .AsNoTracking()
                .Include(producer => producer.Category)
                .Where(producer => producer.IsActive)
                .OrderBy(producer => producer.DisplayOrder)
                .ThenBy(producer => producer.Name)
                .Select(producer => new ProducerListRowViewModel
                {
                    LegacyId = producer.LegacyId,
                    ProducerName = producer.Name,
                    Brand = producer.Brand ?? string.Empty,
                    CategoryName = producer.Category.Name,
                    Description = producer.ShortDescription ?? producer.Description ?? producer.LongDescription ?? string.Empty,
                    PhoneDisplay = producer.PhonePublic ?? string.Empty,
                    Url = $"/productores/{producer.LegacyId}"
                })
                .ToListAsync();
        }
        catch
        {
            rows = [];
        }

        if (rows.Count == 0)
        {
            rows = GetFallbackProveedores();
        }

        return new ProveedoresPageViewModel
        {
            HeroImagePath = "/media/assets/proveedores-locales/top-view-meat-with-garlic-herbs-scaled.jpg",
            Rows = rows
        };
    }

    public async Task<CategoryPageViewModel?> GetCategoryAsync(string slug)
    {
        Category? category;
        try
        {
            category = await ResolveCategoryAsync(slug);
        }
        catch
        {
            category = null;
        }

        var fallback = FindFallbackCategory(slug);

        if (category is null && fallback is null)
        {
            return null;
        }

        var resolvedSlug = category?.Slug ?? fallback!.Slug;
        List<ProducerListRowViewModel> rows;

        try
        {
            rows = await dbContext.Producers
                .AsNoTracking()
                .Include(producer => producer.Category)
                .Where(producer => producer.IsActive && (producer.Category.Slug == resolvedSlug || producer.Category.Aliases.Any(alias => alias.Slug == resolvedSlug)))
                .OrderBy(producer => producer.DisplayOrder)
                .ThenBy(producer => producer.Name)
                .Select(producer => new ProducerListRowViewModel
                {
                    LegacyId = producer.LegacyId,
                    ProducerName = producer.Name,
                    Brand = producer.Brand ?? string.Empty,
                    CategoryName = producer.Category.Name,
                    Description = producer.ShortDescription ?? producer.Description ?? producer.LongDescription ?? string.Empty,
                    PhoneDisplay = producer.PhonePublic ?? string.Empty,
                    Url = $"/productores/{producer.LegacyId}"
                })
                .ToListAsync();
        }
        catch
        {
            rows = [];
        }

        if (rows.Count == 0)
        {
            rows = GetFallbackCategoryRows(resolvedSlug);
        }

        var display = category?.Name ?? fallback!.Name;
        var chips = (category?.Slug ?? fallback!.Slug) switch
        {
            "bebidas-artesanales" => fallback!.Chips,
            "salsas-condimentos" => fallback!.Chips,
            _ => fallback!.Chips
        };

        return new CategoryPageViewModel
        {
            Slug = resolvedSlug,
            CategoryName = display,
            BannerImagePath = fallback!.BannerPath,
            Chips = chips.Select((label, index) => new ChipViewModel
            {
                Label = label,
                ThemeClass = ThemeClassByIndex(index)
            }).ToList(),
            Rows = rows
        };
    }

    public async Task<ProducerDetailViewModel?> GetProducerAsync(string legacyId)
    {
        Producer? producer;

        try
        {
            producer = await dbContext.Producers
                .AsNoTracking()
                .Include(item => item.Category)
                .Include(item => item.Images)
                    .ThenInclude(image => image.Asset)
                .Include(item => item.SocialLinks)
                .Include(item => item.ExternalLinks)
                .FirstOrDefaultAsync(item => item.LegacyId == legacyId);
        }
        catch
        {
            producer = null;
        }

        if (producer is null)
        {
            return legacyId == "prod-001" ? GetFallbackProducer() : null;
        }

        var category = FindFallbackCategory(producer.Category.Slug) ?? FindFallbackCategory("salsas-condimentos")!;
        return MapProducerDetail(producer, category);
    }

    private async Task<List<VisualCategoryDefinition>> LoadVisibleCategoriesAsync()
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Id)
            .ToListAsync();

        if (categories.Count == 0)
        {
            return FallbackCategories.ToList();
        }

        return categories.Select(category => FindFallbackCategory(category.Slug) ?? new VisualCategoryDefinition(category.Slug, category.Name.ToUpperInvariant(), $"/media/assets/categorias-home/{category.Slug}.jpg", $"/media/assets/banners-categorías/{category.Slug}.png", ThemeClassByIndex(category.Id), $"/media/assets/banners-categorías/{category.Slug}.png", [category.Name.ToUpperInvariant()])).ToList();
    }

    private async Task<Category?> ResolveCategoryAsync(string slug)
    {
        var normalized = NormalizeSlug(slug);
        return await dbContext.Categories
            .AsNoTracking()
            .Include(category => category.Aliases)
            .FirstOrDefaultAsync(category => category.Slug == normalized || category.Aliases.Any(alias => alias.Slug == normalized));
    }

    private static VisualCategoryDefinition? FindFallbackCategory(string slug)
        => FallbackCategories.FirstOrDefault(category => string.Equals(category.Slug, NormalizeSlug(slug), StringComparison.OrdinalIgnoreCase));

    private static CategoryCardViewModel MapCategoryCard(VisualCategoryDefinition category)
    {
        return new CategoryCardViewModel
        {
            Name = category.Name,
            Slug = category.Slug,
            ImagePath = category.ImagePath,
            ThemeClass = category.ThemeClass
        };
    }

    private static ProducerDetailViewModel GetFallbackProducer()
    {
        var category = FindFallbackCategory("salsas-condimentos")!;
        return new ProducerDetailViewModel
        {
            Slug = category.Slug,
            CategoryName = category.Name,
            BannerImagePath = category.BannerPath,
            ProducerName = "RUBÍ NEREIDA SOTELO MENDÍVIL",
            Brand = "ABUELA MACHA",
            Description = "SALSAS MACHA EN DISTINTOS NIVELES DE PICOR Y SABORES FRUTALES.",
            Products = "Salsas macha, condimentos y mezclas artesanales.",
            Municipality = "Chihuahua",
            PhoneDisplay = "6271509265",
            PhoneLink = "tel:6271509265",
            Email = null,
            WhatsappDisplay = null,
            WhatsappLink = null,
            Images = [],
            SocialLinks = [
                new SocialLinkViewModel { Label = "Facebook", Url = "#", IconPath = "/media/assets/iconos/facebook.png" },
                new SocialLinkViewModel { Label = "Instagram", Url = "#", IconPath = "/media/assets/iconos/instagram.png" }
            ],
            ExternalLinks = []
        };
    }

    private static ProducerDetailViewModel MapProducerDetail(Producer producer, VisualCategoryDefinition category)
    {
        return new ProducerDetailViewModel
        {
            Slug = category.Slug,
            CategoryName = category.Name,
            BannerImagePath = category.BannerPath,
            ProducerName = producer.Name,
            Brand = producer.Brand ?? string.Empty,
            Description = producer.ShortDescription ?? producer.Description ?? producer.LongDescription ?? string.Empty,
            Products = producer.Products ?? string.Empty,
            Municipality = producer.Municipality ?? string.Empty,
            PhoneDisplay = producer.PhonePublic ?? string.Empty,
            PhoneLink = string.IsNullOrWhiteSpace(producer.PhonePublic) ? null : $"tel:{OnlyDigits(producer.PhonePublic)}",
            Email = producer.EmailPublic,
            WhatsappDisplay = producer.Whatsapp,
            WhatsappLink = string.IsNullOrWhiteSpace(producer.Whatsapp) ? null : $"https://wa.me/{OnlyDigits(producer.Whatsapp)}",
            Images = producer.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => new ProducerImageViewModel
                {
                    Url = image.Asset.RelativePath.StartsWith("/", StringComparison.Ordinal) ? image.Asset.RelativePath : $"/{image.Asset.RelativePath}",
                    AltText = image.AltText ?? image.Asset.AltText ?? producer.Name,
                    IsPrimary = image.IsPrimary
                })
                .ToList(),
            SocialLinks = producer.SocialLinks
                .OrderBy(link => link.DisplayOrder)
                .Select(link => new SocialLinkViewModel
                {
                    Label = link.Platform,
                    Url = link.Url,
                    IconPath = SocialIconPath(link.Platform)
                })
                .Where(link => !string.IsNullOrWhiteSpace(link.IconPath))
                .ToList(),
            ExternalLinks = producer.ExternalLinks
                .OrderBy(link => link.DisplayOrder)
                .Select(link => new ExternalLinkViewModel
                {
                    Label = link.Label,
                    Url = link.Url
                })
                .ToList()
        };
    }

    private static List<ProducerListRowViewModel> GetFallbackProveedores()
    {
        return
        [
            new ProducerListRowViewModel
            {
                LegacyId = "prod-001",
                ProducerName = "RUBÍ NEREIDA SOTELO MENDÍVIL",
                Brand = "ABUELA MACHA",
                CategoryName = "SALSAS Y CONDIMENTOS",
                Description = "SALSAS MACHA EN DISTINTOS NIVELES DE PICOR Y SABORES FRUTALES.",
                PhoneDisplay = "6271509265",
                Url = "/productores/prod-001"
            },
            new ProducerListRowViewModel
            {
                LegacyId = "prod-002",
                ProducerName = "ANA VIRGINIA ROCHA CARRILLO",
                Brand = "GOLDEN PECANS",
                CategoryName = "NUEZ Y DERIVADOS",
                Description = "PRODUCTOS ARTESANALES DERIVADOS DE NUEZ Y HOJA DE NOGAL.",
                PhoneDisplay = "6145159396",
                Url = "/productores/prod-002"
            }
        ];
    }

    private static List<ProducerListRowViewModel> GetFallbackCategoryRows(string slug)
    {
        if (string.Equals(slug, "bebidas-artesanales", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new ProducerListRowViewModel { LegacyId = "prod-101", ProducerName = "ROSA AZUCENA BORUNDA ROSALES", Brand = "SOTOL ALAMEDA", CategoryName = "BEBIDAS ARTESANALES", Description = "SOTOL ARTESANAL", PhoneDisplay = "6141972590", Url = "/productores/prod-101" },
                new ProducerListRowViewModel { LegacyId = "prod-102", ProducerName = "ROSA AZUCENA BORUNDA ROSALES", Brand = "SOTOL ALAMEDA", CategoryName = "BEBIDAS ARTESANALES", Description = "SOTOL ARTESANAL", PhoneDisplay = "6141972590", Url = "/productores/prod-102" }
            ];
        }

        if (string.Equals(slug, "salsas-condimentos", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new ProducerListRowViewModel { LegacyId = "prod-001", ProducerName = "RUBÍ NEREIDA SOTELO MENDÍVIL", Brand = "ABUELA MACHA", CategoryName = "SALSAS Y CONDIMENTOS", Description = "SALSAS MACHA EN DISTINTOS NIVELES DE PICOR Y SABORES FRUTALES.", PhoneDisplay = "6271509265", Url = "/productores/prod-001" },
                new ProducerListRowViewModel { LegacyId = "prod-002", ProducerName = "RUBÍ NEREIDA SOTELO MENDÍVIL", Brand = "ABUELA MACHA", CategoryName = "SALSAS Y CONDIMENTOS", Description = "SALSAS MACHA EN DISTINTOS NIVELES DE PICOR Y SABORES FRUTALES.", PhoneDisplay = "6271509265", Url = "/productores/prod-002" }
            ];
        }

        return [];
    }

    private static string ThemeClassByIndex(int index)
        => (index % 4) switch
        {
            0 => "theme-blue",
            1 => "theme-pink",
            2 => "theme-purple",
            _ => "theme-yellow"
        };

    private static string NormalizeSlug(string slug)
        => slug.Trim().ToLowerInvariant();

    private static string SocialIconPath(string platform)
        => platform.ToLowerInvariant() switch
        {
            "facebook" => "/media/assets/iconos/facebook.png",
            "instagram" => "/media/assets/iconos/instagram.png",
            _ => string.Empty
        };

    private static string OnlyDigits(string value)
        => new(value.Where(char.IsDigit).ToArray());
}

public sealed record VisualCategoryDefinition(string Slug, string Name, string ImagePath, string BannerPath, string ThemeClass, string BannerIconPath, IReadOnlyList<string> Chips);

public sealed class HomePageViewModel
{
    public string BannerImagePath { get; set; } = string.Empty;

    public List<VisualCtaDefinition> Ctas { get; set; } = [];

    public List<CategoryCardViewModel> Categories { get; set; } = [];
}

public sealed class VisualCtaDefinition
{
    public VisualCtaDefinition(string title, string url, string imagePath, string cssClass)
    {
        Title = title;
        Url = url;
        ImagePath = imagePath;
        CssClass = cssClass;
    }

    public string Title { get; }

    public string Url { get; }

    public string ImagePath { get; }

    public string CssClass { get; }
}

public sealed class CategoryCardViewModel
{
    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    public string ThemeClass { get; set; } = string.Empty;
}

public sealed class ProveedoresPageViewModel
{
    public string HeroImagePath { get; set; } = string.Empty;

    public List<ProducerListRowViewModel> Rows { get; set; } = [];
}

public sealed class CategoryPageViewModel
{
    public string Slug { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string BannerImagePath { get; set; } = string.Empty;

    public List<ChipViewModel> Chips { get; set; } = [];

    public List<ProducerListRowViewModel> Rows { get; set; } = [];
}

public sealed class ChipViewModel
{
    public string Label { get; set; } = string.Empty;

    public string ThemeClass { get; set; } = string.Empty;
}

public sealed class ProducerListRowViewModel
{
    public string LegacyId { get; set; } = string.Empty;

    public string ProducerName { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string PhoneDisplay { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}

public sealed class ProducerDetailViewModel
{
    public string Slug { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string BannerImagePath { get; set; } = string.Empty;

    public string ProducerName { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Products { get; set; } = string.Empty;

    public string Municipality { get; set; } = string.Empty;

    public string PhoneDisplay { get; set; } = string.Empty;

    public string? PhoneLink { get; set; }

    public string? Email { get; set; }

    public string? WhatsappDisplay { get; set; }

    public string? WhatsappLink { get; set; }

    public List<ProducerImageViewModel> Images { get; set; } = [];

    public List<SocialLinkViewModel> SocialLinks { get; set; } = [];

    public List<ExternalLinkViewModel> ExternalLinks { get; set; } = [];
}

public sealed class ProducerImageViewModel
{
    public string Url { get; set; } = string.Empty;

    public string AltText { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
}

public sealed class SocialLinkViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string IconPath { get; set; } = string.Empty;
}

public sealed class ExternalLinkViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}