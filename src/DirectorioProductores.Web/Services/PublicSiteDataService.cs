using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DirectorioProductores.Application.Catalog;
using DirectorioProductores.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Web.Services;

public sealed class PublicSiteDataService(DirectoryDbContext dbContext)
{
    private static readonly IReadOnlyList<VisualCtaDefinition> Ctas =
    [
        new("ENCUENTRA PROVEEDORES LOCALES", "/proveedores", "/media/assets/cta/encuentra-proveedores-locales.jpg", "cta-blue"),
        new("ÚNETE A LA RED CONSUME AGRO", "#", "/media/assets/cta/unete-red-consume-agro.jpg", "cta-purple"),
        new("CONTÁCTANOS", "#", "/media/assets/cta/contactanos.jpg", "cta-gray")
    ];

    public async Task<HomePageViewModel> GetHomeAsync()
    {
        var categoriesBySlug = (await dbContext.Categories.AsNoTracking().ToListAsync())
            .ToDictionary(item => item.Slug, StringComparer.OrdinalIgnoreCase);
        return new HomePageViewModel
        {
            BannerImagePath = "/media/assets/banner-home/banner-home-red-consume-agro.png",
            Ctas = Ctas.ToList(),
            Categories = PublicCategoryCatalog.Categories
                .Where(item => categoriesBySlug.ContainsKey(item.Slug))
                .Select(item => MapCategoryCard(item, categoriesBySlug[item.Slug].Name))
                .ToList()
        };
    }

    public async Task<ProveedoresPageViewModel> GetProveedoresAsync(string? searchQuery = null)
    {
        var query = searchQuery?.Trim() ?? string.Empty;
        var offerings = await dbContext.Offerings.AsNoTracking()
            .Include(item => item.Producer)
            .Include(item => item.Category)
            .OrderBy(item => item.SourceRow)
            .ToListAsync();
        if (query.Length > 0) offerings = offerings.Where(item => Matches(item, query)).ToList();

        var rows = offerings.GroupBy(item => item.ProducerId)
            .Select(group =>
            {
                var first = group.First();
                return new ProducerListRowViewModel
                {
                    ProducerId = $"p-{first.ProducerId}",
                    ProducerName = first.Producer.FullName,
                    Brand = string.Join(", ", group.Select(item => item.Brand).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct()),
                    CategoryName = string.Join(", ", group.Select(item => item.Category.Name).Distinct()),
                    Description = string.Join(", ", group.Select(item => item.Products).Distinct()),
                    PhoneDisplay = group.Select(item => item.ContactNumber).FirstOrDefault(item => !string.IsNullOrWhiteSpace(item)) ?? string.Empty,
                    Url = $"/productores/p-{first.ProducerId}"
                };
            }).ToList();
        return new ProveedoresPageViewModel
        {
            HeroImagePath = "/media/assets/proveedores-locales/top-view-meat-with-garlic-herbs-scaled.jpg",
            SearchQuery = query,
            Rows = rows
        };
    }

    public async Task<CategoryPageViewModel?> GetCategoryAsync(string slug)
    {
        var visual = PublicCategoryCatalog.FindBySlug(slug);
        if (visual is null) return null;
        var category = await dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(item => item.Slug == visual.Slug);
        if (category is null) return null;
        var offerings = await dbContext.Offerings.AsNoTracking()
            .Include(item => item.Producer)
            .Where(item => item.CategoryId == category.Id)
            .OrderBy(item => item.SourceRow)
            .ToListAsync();
        return new CategoryPageViewModel
        {
            Slug = visual.Slug,
            CategoryName = category.Name,
            BannerImagePath = visual.BannerImagePath,
            Chips = visual.Chips.Select((label, index) => new ChipViewModel
            {
                Label = label,
                ThemeClass = $"theme-{new[] { "blue", "pink", "purple", "yellow" }[index % 4]}",
                IconPath = visual.ChipIconPaths.ElementAtOrDefault(index)
            }).ToList(),
            Rows = offerings.Select(item => new ProducerListRowViewModel
            {
                ProducerId = $"p-{item.ProducerId}",
                ProducerName = item.Producer.FullName,
                Brand = item.Brand ?? string.Empty,
                CategoryName = category.Name,
                Description = item.Products,
                PhoneDisplay = item.ContactNumber ?? string.Empty,
                Url = $"/productores/p-{item.ProducerId}"
            }).ToList()
        };
    }

    public async Task<ProducerDetailViewModel?> GetProducerAsync(string producerId)
    {
        if (!producerId.StartsWith("p-", StringComparison.OrdinalIgnoreCase)
            || !int.TryParse(producerId.AsSpan(2), out var id)) return null;
        var producer = await dbContext.Producers.AsNoTracking()
            .Include(item => item.Offerings).ThenInclude(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (producer is null) return null;
        var offerings = producer.Offerings.OrderBy(item => item.SourceRow).ToList();
        if (offerings.Count == 0) return null;
        var first = offerings[0];
        var visual = PublicCategoryCatalog.FindBySlug(first.Category.Slug);
        var phone = offerings.Select(item => item.ContactNumber).FirstOrDefault(item => !string.IsNullOrWhiteSpace(item));
        var socialText = string.Join("\n", offerings.Select(item => item.SocialPage).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct());
        return new ProducerDetailViewModel
        {
            Slug = first.Category.Slug,
            CategoryName = first.Category.Name,
            BannerImagePath = visual?.BannerImagePath ?? string.Empty,
            ProducerName = producer.FullName,
            Brand = string.Join(", ", offerings.Select(item => item.Brand).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct()),
            Description = first.ProductDescription,
            Products = string.Join(", ", offerings.Select(item => item.Products).Distinct()),
            PhoneDisplay = phone ?? string.Empty,
            PhoneLink = string.IsNullOrWhiteSpace(phone) ? null : $"tel:{OnlyDigits(phone)}",
            Email = offerings.Select(item => item.Email).FirstOrDefault(item => !string.IsNullOrWhiteSpace(item)),
            SocialPageText = socialText,
            SocialLinks = ExtractSocialLinks(socialText),
            Links = ExtractLinks(socialText),
            Offerings = offerings.Select(item => new ProducerOfferingViewModel
            {
                Category = item.Category.Name,
                Brand = item.Brand,
                Products = item.Products,
                Description = item.ProductDescription
            }).ToList()
        };
    }

    private static CategoryCardViewModel MapCategoryCard(PublicCategoryDefinition item, string name) => new()
    {
        Name = name, Slug = item.Slug, ImagePath = item.HomeImagePath, ThemeClass = item.ThemeClass
    };

    private static bool Matches(DirectoryOffering item, string query)
    {
        var search = Normalize(query);
        return new[] { item.Producer.FullName, item.Brand, item.Products, item.ProductDescription,
            item.Category.Name, item.ContactNumber, item.Email }
            .Any(value => value is not null && Normalize(value).Contains(search, StringComparison.Ordinal));
    }

    private static string Normalize(string value)
    {
        var decomposed = value.ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var result = new StringBuilder();
        foreach (var character in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark) result.Append(character);
        return result.ToString();
    }

    private static string OnlyDigits(string value) => new(value.Where(char.IsDigit).ToArray());

    private static List<SocialLinkViewModel> ExtractSocialLinks(string text)
    {
        var links = new List<SocialLinkViewModel>();
        foreach (Match match in Regex.Matches(text, @"https?://[^\s,;]+", RegexOptions.IgnoreCase))
        {
            var url = match.Value.TrimEnd('.', ')');
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) continue;
            string? platform = uri.Host.Contains("facebook", StringComparison.OrdinalIgnoreCase) ? "Facebook"
                : uri.Host.Contains("instagram", StringComparison.OrdinalIgnoreCase) ? "Instagram" : null;
            if (platform is null || links.Any(item => item.Label == platform && item.Url == url)) continue;
            links.Add(new SocialLinkViewModel
            {
                Label = platform, Url = url, IconPath = $"/media/assets/iconos/{platform.ToLowerInvariant()}.png"
            });
        }
        return links;
    }

    private static List<DirectoryLinkViewModel> ExtractLinks(string text)
    {
        return Regex.Matches(text, @"https?://[^\s,;]+", RegexOptions.IgnoreCase)
            .Select(match => match.Value.TrimEnd('.', ')'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .Select(url => new DirectoryLinkViewModel
            {
                Label = new Uri(url).Host,
                Url = url
            }).ToList();
    }
}

public sealed record VisualCtaDefinition(string Title, string Url, string ImagePath, string CssClass);
public sealed class HomePageViewModel
{
    public string BannerImagePath { get; set; } = string.Empty;
    public List<VisualCtaDefinition> Ctas { get; set; } = [];
    public List<CategoryCardViewModel> Categories { get; set; } = [];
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
    public string ProducerId { get; set; } = string.Empty;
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
    public string PhoneDisplay { get; set; } = string.Empty;
    public string? PhoneLink { get; set; }
    public string? Email { get; set; }
    public string SocialPageText { get; set; } = string.Empty;
    public List<ProducerOfferingViewModel> Offerings { get; set; } = [];
    public List<ProducerImageViewModel> Images { get; set; } = [];
    public List<SocialLinkViewModel> SocialLinks { get; set; } = [];
    public List<DirectoryLinkViewModel> Links { get; set; } = [];
}
public sealed class ProducerOfferingViewModel
{
    public string Category { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string Products { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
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
public sealed class DirectoryLinkViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
