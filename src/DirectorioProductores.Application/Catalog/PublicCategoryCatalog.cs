namespace DirectorioProductores.Application.Catalog;

public sealed record PublicCategoryDefinition(
    string Slug,
    string Name,
    string ThemeClass,
    string HomeImagePath,
    string BannerImagePath,
    IReadOnlyList<string> Chips,
    IReadOnlyList<string> ChipIconPaths);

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
            ]),
        new(
            "carnicos-embutidos",
            "CÁRNICOS Y EMBUTIDOS",
            "theme-pink",
            "/media/assets/categorias-home/carnicos-embutidos.jpg",
            "/media/assets/banners-categorías/carnicos-embutidos.png",
            [],
            []),
        new(
            "lacteos-derivados",
            "LÁCTEOS Y DERIVADOS",
            "theme-purple",
            "/media/assets/categorias-home/lacteos-derivados.jpg",
            "/media/assets/banners-categorías/lacteos-derivados.png",
            [],
            []),
        new(
            "frutos-secos-nueces",
            "FRUTOS SECOS, NUECES Y DERIVADOS",
            "theme-pink",
            "/media/assets/categorias-home/frutos-secos-nueces.jpg",
            "/media/assets/banners-categorías/frutos-secos-nueces.png",
            [],
            []),
        new(
            "miel-colmena",
            "MIEL Y PRODUCTOS DE COLMENA",
            "theme-purple",
            "/media/assets/categorias-home/miel-colmena.jpg",
            "/media/assets/banners-categorías/miel-colmena.png",
            [],
            []),
        new(
            "conservas-dulceria",
            "CONSERVAS, ENVASADOS Y DULCERÍA REGIONAL",
            "theme-yellow",
            "/media/assets/categorias-home/conservas-dulceria.jpg",
            "/media/assets/banners-categorías/conservas-dulceria.png",
            [],
            []),
        new(
            "panaderia-reposteria",
            "PANADERÍA Y REPOSTERÍA",
            "theme-yellow",
            "/media/assets/categorias-home/panaderia-reposteria.jpg",
            "/media/assets/banners-categorías/panaderia-reposteria.png",
            [],
            []),
        new(
            "salsas-condimentos",
            "SALSAS Y CONDIMENTOS",
            "theme-blue",
            "/media/assets/categorias-home/salsas-condimentos.jpg",
            "/media/assets/banners-categorías/salsas-condimentos.png",
            [],
            []),
        new(
            "productos-naturales-belleza",
            "PRODUCTOS NATURALES Y DE BELLEZA",
            "theme-pink",
            "/media/assets/categorias-home/productos-naturales-belleza.jpg",
            "/media/assets/banners-categorías/productos-naturales-belleza.png",
            [],
            []),
        new(
            "artesanias-accesorios",
            "ARTESANÍAS Y ACCESORIOS REGIONALES",
            "theme-purple",
            "/media/assets/categorias-home/artesanias-accesorios.png",
            "/media/assets/banners-categorías/artesanias-accesorios.png",
            [],
            []),
        new(
            "harinas-polvos-granos",
            "HARINAS, POLVOS Y GRANOS",
            "theme-yellow",
            "/media/assets/categorias-home/harinas-polvos-granos.jpg",
            "/media/assets/banners-categorías/harinas-polvos-granos.png",
            [],
            []),
        new(
            "otros-productos-servicios",
            "OTROS PRODUCTOS Y SERVICIOS",
            "theme-blue",
            "/media/assets/categorias-home/otros-productos-servicios.jpg",
            "/media/assets/banners-categorías/otros-productos-servicios.png",
            [],
            [])
    ];

    private static readonly Dictionary<string, PublicCategoryDefinition> PublicSlugIndex =
        Categories.ToDictionary(category => category.Slug, StringComparer.OrdinalIgnoreCase);

    public static PublicCategoryDefinition? FindBySlug(string slug)
        => PublicSlugIndex.GetValueOrDefault(NormalizeSlug(slug));

    public static string NormalizeSlug(string slug)
        => slug.Trim().ToLowerInvariant();

}
