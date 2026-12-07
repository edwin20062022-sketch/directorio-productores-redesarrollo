namespace DirectorioProductores.Application.Catalog;

public sealed record PublicCategoryDefinition(
    string Slug,
    string Name,
    string ThemeClass,
    string HomeImagePath,
    string BannerImagePath,
    IReadOnlyList<string> Chips,
    IReadOnlyList<string> ChipIconPaths,
    IReadOnlyList<string> LegacySlugs);

public static class PublicCategoryCatalog
{
    public static IReadOnlyList<PublicCategoryDefinition> Categories { get; } =
    [
        new(
            "bebidas-artesanales",
            "BEBIDAS ARTESANALES",
            "theme-blue",
            "/media/assets/categorias-home/bebidas-artesanales.jpg",
            "/media/assets/banners-categorías/bebidas-artesanales.png",
            ["LECHUGUILLA", "SOTOL", "HIDROMIEL", "VINO", "CERVEZA ARTESANAL"],
            [
                "/media/assets/bebidas/1lechugilla.png",
                "/media/assets/bebidas/2sotol.png",
                "/media/assets/bebidas/3hidromiel.png",
                "/media/assets/bebidas/4vino.png",
                "/media/assets/bebidas/5cervezaartesanal.png"
            ],
            ["bebidas-artesanales"]),
        new(
            "carnicos-embutidos",
            "CÁRNICOS Y EMBUTIDOS",
            "theme-pink",
            "/media/assets/categorias-home/carnicos-embutidos.jpg",
            "/media/assets/banners-categorías/carnicos-embutidos.png",
            [],
            [],
            ["carnicos-y-embutidos"]),
        new(
            "lacteos-derivados",
            "LÁCTEOS Y DERIVADOS",
            "theme-purple",
            "/media/assets/categorias-home/lacteos-derivados.jpg",
            "/media/assets/banners-categorías/lacteos-derivados.png",
            [],
            [],
            ["lacteos-y-derivados"]),
        new(
            "frutos-secos-nueces",
            "FRUTOS SECOS, NUECES Y DERIVADOS",
            "theme-pink",
            "/media/assets/categorias-home/frutos-secos-nueces.jpg",
            "/media/assets/banners-categorías/frutos-secos-nueces.png",
            [],
            [],
            ["nuez-y-derivados"]),
        new(
            "miel-colmena",
            "MIEL Y PRODUCTOS DE COLMENA",
            "theme-purple",
            "/media/assets/categorias-home/miel-colmena.jpg",
            "/media/assets/banners-categorías/miel-colmena.png",
            [],
            [],
            ["apicultura"]),
        new(
            "conservas-dulceria",
            "CONSERVAS, ENVASADOS Y DULCERÍA REGIONAL",
            "theme-yellow",
            "/media/assets/categorias-home/conservas-dulceria.jpg",
            "/media/assets/banners-categorías/conservas-dulceria.png",
            [],
            [],
            ["botanas-y-snacks"]),
        new(
            "panaderia-reposteria",
            "PANADERÍA Y REPOSTERÍA",
            "theme-yellow",
            "/media/assets/categorias-home/panaderia-reposteria.jpg",
            "/media/assets/banners-categorías/panaderia-reposteria.png",
            [],
            [],
            []),
        new(
            "salsas-condimentos",
            "SALSAS Y CONDIMENTOS",
            "theme-blue",
            "/media/assets/categorias-home/salsas-condimentos.jpg",
            "/media/assets/banners-categorías/salsas-condimentos.png",
            [],
            [],
            ["salsas-y-condimentos"]),
        new(
            "productos-naturales-belleza",
            "PRODUCTOS NATURALES Y DE BELLEZA",
            "theme-pink",
            "/media/assets/categorias-home/productos-naturales-belleza.jpg",
            "/media/assets/banners-categorías/productos-naturales-belleza.png",
            [],
            [],
            ["cosmetica-natural"]),
        new(
            "artesanias-accesorios",
            "ARTESANÍAS Y ACCESORIOS REGIONALES",
            "theme-purple",
            "/media/assets/categorias-home/artesanias-accesorios.png",
            "/media/assets/banners-categorías/artesanias-accesorios.png",
            [],
            [],
            ["artesanias"]),
        new(
            "harinas-polvos-granos",
            "HARINAS, POLVOS Y GRANOS",
            "theme-yellow",
            "/media/assets/categorias-home/harinas-polvos-granos.jpg",
            "/media/assets/banners-categorías/harinas-polvos-granos.png",
            [],
            [],
            ["productos-agricolas"]),
        new(
            "otros-productos-servicios",
            "OTROS PRODUCTOS Y SERVICIOS",
            "theme-blue",
            "/media/assets/categorias-home/otros-productos-servicios.jpg",
            "/media/assets/banners-categorías/otros-productos-servicios.png",
            [],
            [],
            ["mascotas", "servicios-profesionales"])
    ];

    private static readonly Dictionary<string, PublicCategoryDefinition> PublicSlugIndex =
        Categories.ToDictionary(category => category.Slug, StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, PublicCategoryDefinition> LegacySlugIndex =
        Categories
            .SelectMany(category => category.LegacySlugs.Select(legacySlug => new { LegacySlug = legacySlug, Category = category }))
            .ToDictionary(item => item.LegacySlug, item => item.Category, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlySet<string> PublicSlugs { get; } =
        PublicSlugIndex.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static IReadOnlySet<string> LegacySlugs { get; } =
        LegacySlugIndex.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static IReadOnlySet<string> KnownCategoryBannerFileNames { get; } =
        Categories
            .Select(category => ExtractFileName(category.BannerImagePath))
            .Concat(
            [
                "1banner_bebidas.png",
                "2banner_carnicos.png",
                "3banner_lacteos.png",
                "4banner_frutossecos.png",
                "5banner_miel.png",
                "6banner-conservas.png",
                "6banner_conservas.png",
                "7banner_reposteria.png",
                "7banner_salsas.png",
                "8banner_salsas.png",
                "8banner_productosbelleza.png",
                "9banner_productosbelleza.png",
                "9banner_artesania-1.png",
                "10banner_artesania-1.png",
                "10banner_harinas.png",
                "11banner_harinas.png",
                "11banner_otrosservicios.png",
                "12banner_otrosservicios.png"
            ])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static PublicCategoryDefinition? FindBySlug(string slug)
        => PublicSlugIndex.GetValueOrDefault(NormalizeSlug(slug));

    public static PublicCategoryDefinition? FindBySlugOrAlias(string slug)
    {
        var normalized = NormalizeSlug(slug);
        return PublicSlugIndex.GetValueOrDefault(normalized)
            ?? LegacySlugIndex.GetValueOrDefault(normalized);
    }

    public static bool TryGetByLegacySlug(string legacySlug, out PublicCategoryDefinition category)
    {
        var normalized = NormalizeSlug(legacySlug);
        return LegacySlugIndex.TryGetValue(normalized, out category!);
    }

    public static bool IsKnownCategoryBannerFileName(string fileName)
        => KnownCategoryBannerFileNames.Contains(fileName.Trim());

    public static string NormalizeSlug(string slug)
        => slug.Trim().ToLowerInvariant();

    private static string ExtractFileName(string value)
    {
        var normalized = value.Replace('\\', '/');
        var separatorIndex = normalized.LastIndexOf('/');
        return separatorIndex >= 0 ? normalized[(separatorIndex + 1)..] : normalized;
    }
}
