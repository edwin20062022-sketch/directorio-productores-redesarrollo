using System.Globalization;
using System.Text;
using DirectorioProductores.Application.Catalog;
using DirectorioProductores.Domain.Entities;
using DirectorioProductores.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace DirectorioProductores.Web.Services;

public sealed class PublicSiteDataService(ApplicationDbContext dbContext, IHostEnvironment hostEnvironment)
{
    private static readonly IReadOnlyList<VisualCtaDefinition> Ctas =
    [
        new("ENCUENTRA PROVEEDORES LOCALES", "/proveedores", "/media/assets/cta/encuentra-proveedores-locales.jpg", "cta-blue"),
        new("ÚNETE A LA RED CONSUME AGRO", "#", "/media/assets/cta/unete-red-consume-agro.jpg", "cta-purple"),
        new("CONTÁCTANOS", "#", "/media/assets/cta/contactanos.jpg", "cta-gray")
    ];

    private const string SearchCollation = "Latin1_General_100_CI_AI";

    private bool CanUseDevelopmentFallback => hostEnvironment.IsDevelopment();

    public async Task<HomePageViewModel> GetHomeAsync()
    {
        List<CategoryCardViewModel> categories;

        try
        {
            categories = await LoadVisibleCategoriesAsync();
        }
        catch when (CanUseDevelopmentFallback)
        {
            categories = PublicCategoryCatalog.Categories
                .Select(category => MapCategoryCard(category))
                .ToList();
        }

        return new HomePageViewModel
        {
            BannerImagePath = "/media/assets/banner-home/banner-home-red-consume-agro.png",
            Ctas = Ctas.ToList(),
            Categories = categories
        };
    }

    public async Task<ProveedoresPageViewModel> GetProveedoresAsync(string? searchQuery = null)
    {
        var normalizedSearchQuery = NormalizeSearchQuery(searchQuery);
        var matchedCatalogSlugs = GetMatchedCatalogSlugs(normalizedSearchQuery);
        List<ProducerListRowViewModel> rows;

        try
        {
            var query = dbContext.Producers
                .AsNoTracking()
                .Where(producer => producer.IsActive);

            if (!string.IsNullOrWhiteSpace(normalizedSearchQuery))
            {
                var pattern = $"%{EscapeLikePattern(normalizedSearchQuery)}%";

                query = query.Where(producer =>
                    EF.Functions.Like(EF.Functions.Collate(producer.Name, SearchCollation), pattern)
                    || (producer.Brand != null && EF.Functions.Like(EF.Functions.Collate(producer.Brand, SearchCollation), pattern))
                    || (producer.Products != null && EF.Functions.Like(EF.Functions.Collate(producer.Products, SearchCollation), pattern))
                    || (producer.ShortDescription != null && EF.Functions.Like(EF.Functions.Collate(producer.ShortDescription, SearchCollation), pattern))
                    || (producer.Description != null && EF.Functions.Like(EF.Functions.Collate(producer.Description, SearchCollation), pattern))
                    || (producer.LongDescription != null && EF.Functions.Like(EF.Functions.Collate(producer.LongDescription, SearchCollation), pattern))
                    || (producer.Municipality != null && EF.Functions.Like(EF.Functions.Collate(producer.Municipality, SearchCollation), pattern))
                    || (producer.PhonePublic != null && EF.Functions.Like(EF.Functions.Collate(producer.PhonePublic, SearchCollation), pattern))
                    || (producer.EmailPublic != null && EF.Functions.Like(EF.Functions.Collate(producer.EmailPublic, SearchCollation), pattern))
                    || EF.Functions.Like(EF.Functions.Collate(producer.LegacyId, SearchCollation), pattern)
                    || EF.Functions.Like(EF.Functions.Collate(producer.Category.Name, SearchCollation), pattern)
                    || EF.Functions.Like(EF.Functions.Collate(producer.Category.Slug, SearchCollation), pattern)
                    || (producer.Category.Description != null && EF.Functions.Like(EF.Functions.Collate(producer.Category.Description, SearchCollation), pattern))
                    || producer.Category.Aliases.Any(alias => alias.IsActive && EF.Functions.Like(EF.Functions.Collate(alias.Slug, SearchCollation), pattern))
                    || matchedCatalogSlugs.Contains(producer.Category.Slug));
            }

            rows = await query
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
        catch when (CanUseDevelopmentFallback)
        {
            rows = FilterProducerRows(GetFallbackProveedores(), normalizedSearchQuery, matchedCatalogSlugs);
        }

        if (rows.Count == 0 && CanUseDevelopmentFallback && string.IsNullOrWhiteSpace(normalizedSearchQuery))
        {
            rows = GetFallbackProveedores();
        }

        return new ProveedoresPageViewModel
        {
            HeroImagePath = "/media/assets/proveedores-locales/top-view-meat-with-garlic-herbs-scaled.jpg",
            SearchQuery = normalizedSearchQuery,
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
        catch when (CanUseDevelopmentFallback)
        {
            category = null;
        }

        var visualCategory = category is null
            ? PublicCategoryCatalog.FindBySlugOrAlias(slug)
            : PublicCategoryCatalog.FindBySlug(category.Slug);

        if (category is null && (!CanUseDevelopmentFallback || visualCategory is null))
        {
            return null;
        }

        if (visualCategory is null)
        {
            return null;
        }

        var rows = new List<ProducerListRowViewModel>();
        if (category is not null)
        {
            try
            {
                rows = await dbContext.Producers
                    .AsNoTracking()
                    .Where(producer => producer.IsActive && producer.CategoryId == category.Id)
                    .OrderBy(producer => producer.DisplayOrder)
                    .ThenBy(producer => producer.Name)
                    .Select(producer => new ProducerListRowViewModel
                    {
                        LegacyId = producer.LegacyId,
                        ProducerName = producer.Name,
                        Brand = producer.Brand ?? string.Empty,
                        CategoryName = category.Name,
                        Description = producer.ShortDescription ?? producer.Description ?? producer.LongDescription ?? string.Empty,
                        PhoneDisplay = producer.PhonePublic ?? string.Empty,
                        Url = $"/productores/{producer.LegacyId}"
                    })
                    .ToListAsync();
            }
            catch when (CanUseDevelopmentFallback)
            {
                rows = [];
            }
        }

        if (rows.Count == 0 && CanUseDevelopmentFallback)
        {
            rows = GetFallbackCategoryRows(visualCategory.Slug);
        }

        return new CategoryPageViewModel
        {
            Slug = visualCategory.Slug,
            CategoryName = category?.Name ?? visualCategory.Name,
            BannerImagePath = visualCategory.BannerImagePath,
            Chips = visualCategory.Chips.Select((label, index) => new ChipViewModel
            {
                Label = label,
                ThemeClass = ThemeClassByIndex(index),
                IconPath = visualCategory.ChipIconPaths.ElementAtOrDefault(index)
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
                .FirstOrDefaultAsync(item => item.LegacyId == legacyId && item.IsActive);
        }
        catch when (CanUseDevelopmentFallback)
        {
            producer = null;
        }

        if (producer is null)
        {
            return CanUseDevelopmentFallback && legacyId == "prod-001" ? GetFallbackProducer() : null;
        }

        var category = PublicCategoryCatalog.FindBySlug(producer.Category.Slug)
            ?? PublicCategoryCatalog.FindBySlug("otros-productos-servicios")!;

        return MapProducerDetail(producer, category);
    }

    private async Task<List<CategoryCardViewModel>> LoadVisibleCategoriesAsync()
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .ToListAsync();

        if (categories.Count == 0)
        {
            return CanUseDevelopmentFallback
                ? PublicCategoryCatalog.Categories.Select(category => MapCategoryCard(category)).ToList()
                : [];
        }

        var categoriesBySlug = categories.ToDictionary(category => category.Slug, StringComparer.OrdinalIgnoreCase);

        return PublicCategoryCatalog.Categories
            .Where(category => categoriesBySlug.ContainsKey(category.Slug))
            .Select(category =>
            {
                var dbCategory = categoriesBySlug[category.Slug];
                return MapCategoryCard(category, dbCategory.Name);
            })
            .ToList();
    }

    private async Task<Category?> ResolveCategoryAsync(string slug)
    {
        var normalized = PublicCategoryCatalog.NormalizeSlug(slug);

        var category = await dbContext.Categories
            .AsNoTracking()
            .Include(item => item.Aliases.Where(alias => alias.IsActive))
            .FirstOrDefaultAsync(item =>
                item.IsActive
                && (item.Slug == normalized || item.Aliases.Any(alias => alias.IsActive && alias.Slug == normalized)));

        if (category?.Aliases.Any(alias => string.Equals(alias.Slug, normalized, StringComparison.OrdinalIgnoreCase)) == true)
        {
            return category;
        }

        return category;
    }

    private static CategoryCardViewModel MapCategoryCard(PublicCategoryDefinition category, string? nameOverride = null)
    {
        return new CategoryCardViewModel
        {
            Name = nameOverride ?? category.Name,
            Slug = category.Slug,
            ImagePath = category.HomeImagePath,
            ThemeClass = category.ThemeClass
        };
    }

#if DEBUG
    private static ProducerDetailViewModel GetFallbackProducer()
    {
        var category = PublicCategoryCatalog.FindBySlug("salsas-condimentos")!;
        return new ProducerDetailViewModel
        {
            Slug = category.Slug,
            CategoryName = category.Name,
            BannerImagePath = category.BannerImagePath,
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
#else
    private static ProducerDetailViewModel GetFallbackProducer() => new();
#endif

    private static ProducerDetailViewModel MapProducerDetail(Producer producer, PublicCategoryDefinition category)
    {
        return new ProducerDetailViewModel
        {
            Slug = category.Slug,
            CategoryName = producer.Category.Name,
            BannerImagePath = category.BannerImagePath,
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
                .Where(image => image.IsActive && image.Asset.IsActive)
                .OrderBy(image => image.DisplayOrder)
                .Take(3)
                .Select(image => new ProducerImageViewModel
                {
                    Url = image.Asset.RelativePath.StartsWith("/", StringComparison.Ordinal) ? image.Asset.RelativePath : $"/{image.Asset.RelativePath}",
                    AltText = image.AltText ?? image.Asset.AltText ?? producer.Name,
                    IsPrimary = image.IsPrimary
                })
                .ToList(),
            SocialLinks = producer.SocialLinks
                .Where(link => link.IsActive && IsUsableSocialUrl(link.Url))
                .OrderBy(link => link.DisplayOrder)
                .Select(link => new SocialLinkViewModel
                {
                    Label = link.Platform.Trim(),
                    Url = link.Url.Trim(),
                    IconPath = SocialIconPath(link.Platform)
                })
                .Where(link => !string.IsNullOrWhiteSpace(link.IconPath))
                .ToList(),
            ExternalLinks = producer.ExternalLinks
                .Where(link => link.IsActive)
                .OrderBy(link => link.DisplayOrder)
                .Select(link => new ExternalLinkViewModel
                {
                    Label = link.Label,
                    Url = link.Url
                })
                .ToList()
        };
    }

#if DEBUG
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
                CategoryName = "FRUTOS SECOS, NUECES Y DERIVADOS",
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
#else
    private static List<ProducerListRowViewModel> GetFallbackProveedores() => [];

    private static List<ProducerListRowViewModel> GetFallbackCategoryRows(string slug) => [];
#endif

    private static string ThemeClassByIndex(int index)
        => (index % 4) switch
        {
            0 => "theme-blue",
            1 => "theme-pink",
            2 => "theme-purple",
            _ => "theme-yellow"
        };

    private static string SocialIconPath(string platform)
        => platform.Trim().ToLowerInvariant() switch
        {
            "facebook" => "/media/assets/iconos/facebook.png",
            "instagram" => "/media/assets/iconos/instagram.png",
            _ => string.Empty
        };

    private static bool IsUsableSocialUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || url == "#")
        {
            return false;
        }

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private static string NormalizeSearchQuery(string? value)
        => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();

    private static string EscapeLikePattern(string value)
        => value
            .Replace("[", "[[]", StringComparison.Ordinal)
            .Replace("%", "[%]", StringComparison.Ordinal)
            .Replace("_", "[_]", StringComparison.Ordinal);

    private static List<string> GetMatchedCatalogSlugs(string searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return [];
        }

        return PublicCategoryCatalog.Categories
            .Where(category => CategoryMatchesSearch(category, searchQuery))
            .Select(category => category.Slug)
            .ToList();
    }

    private static bool CategoryMatchesSearch(PublicCategoryDefinition category, string searchQuery)
    {
        var normalizedQuery = NormalizeForSearch(searchQuery);
        if (string.IsNullOrWhiteSpace(normalizedQuery))
        {
            return false;
        }

        return ContainsNormalized(category.Name, normalizedQuery)
            || ContainsNormalized(category.Slug, normalizedQuery)
            || category.LegacySlugs.Any(slug => ContainsNormalized(slug, normalizedQuery))
            || category.Chips.Any(chip => ContainsNormalized(chip, normalizedQuery));
    }

    private static List<ProducerListRowViewModel> FilterProducerRows(
        List<ProducerListRowViewModel> rows,
        string searchQuery,
        IReadOnlyCollection<string> matchedCatalogSlugs)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return rows;
        }

        var normalizedQuery = NormalizeForSearch(searchQuery);
        var matchedCategories = matchedCatalogSlugs
            .Select(PublicCategoryCatalog.FindBySlug)
            .Where(category => category is not null)
            .ToList();

        return rows
            .Where(row =>
                ContainsNormalized(row.LegacyId, normalizedQuery)
                || ContainsNormalized(row.ProducerName, normalizedQuery)
                || ContainsNormalized(row.Brand, normalizedQuery)
                || ContainsNormalized(row.CategoryName, normalizedQuery)
                || ContainsNormalized(row.Description, normalizedQuery)
                || ContainsNormalized(row.PhoneDisplay, normalizedQuery)
                || matchedCategories.Any(category => category is not null && ContainsNormalized(row.CategoryName, NormalizeForSearch(category.Name))))
            .ToList();
    }

    private static bool ContainsNormalized(string? source, string normalizedQuery)
        => !string.IsNullOrWhiteSpace(source)
            && NormalizeForSearch(source).Contains(normalizedQuery, StringComparison.Ordinal);

    private static string NormalizeForSearch(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(character);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToLowerInvariant(character));
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string OnlyDigits(string value)
        => new(value.Where(char.IsDigit).ToArray());
}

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

    public string SearchQuery { get; set; } = string.Empty;

    public bool HasSearch => !string.IsNullOrWhiteSpace(SearchQuery);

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

    public string? IconPath { get; set; }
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
