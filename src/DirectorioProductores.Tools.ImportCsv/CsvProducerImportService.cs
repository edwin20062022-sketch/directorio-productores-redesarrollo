using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using DirectorioProductores.Application.Catalog;
using DirectorioProductores.Domain.Entities;
using DirectorioProductores.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Tools.ImportCsv;

internal sealed class CsvProducerImportService(ApplicationDbContext dbContext)
{
    public async Task<ImportSummary> ImportAsync(string csvPath, string mediaRoot, CancellationToken cancellationToken)
    {
        var summary = new ImportSummary { CsvPath = csvPath };

        var batch = new MigrationBatch
        {
            SourceName = "CSV heredado",
            SourceFileName = Path.GetFileName(csvPath),
            Status = "Running",
            StartedAtUtc = DateTimeOffset.UtcNow,
            TotalRecords = 0,
            ImportedRecords = 0,
            FailedRecords = 0
        };

        dbContext.MigrationBatches.Add(batch);
        await dbContext.SaveChangesAsync(cancellationToken);

        var rows = await ReadRowsAsync(csvPath, cancellationToken);
        summary.RowsRead = rows.Count;
        batch.TotalRecords = rows.Count;

        summary.CategoriesCreated += await EnsurePublicCategoriesAsync(cancellationToken);

        var publicSlugs = PublicCategoryCatalog.Categories
            .Select(category => category.Slug)
            .ToArray();

        var categoryCache = await dbContext.Categories
            .Where(category => category.IsActive && publicSlugs.Contains(category.Slug))
            .ToDictionaryAsync(category => category.Slug, cancellationToken);

        var columnValidationIssues = ValidateRequiredColumns(rows);
        foreach (var issue in columnValidationIssues)
        {
            dbContext.MigrationIssues.Add(issue);
            summary.IssuesFound++;
        }

        foreach (var row in rows)
        {
            var result = await ImportRowAsync(row, categoryCache, mediaRoot, batch.Id, cancellationToken);
            summary.ProducersImported += result.Imported ? 1 : 0;
            summary.CategoriesCreated += result.CategoryCreated ? 1 : 0;
            summary.ImagesRegistered += result.ImagesRegistered;
            summary.SocialLinksRegistered += result.SocialLinksRegistered;
            summary.ExternalLinksRegistered += result.ExternalLinksRegistered;
            summary.IssuesFound += result.IssuesFound;
            summary.SkippedRecords += result.Imported ? 0 : 1;
        }

        batch.ImportedRecords = summary.ProducersImported;
        batch.FailedRecords = summary.SkippedRecords;
        batch.CompletedAtUtc = DateTimeOffset.UtcNow;
        batch.Status = summary.SkippedRecords > 0 ? "CompletedWithIssues" : "Completed";

        await dbContext.SaveChangesAsync(cancellationToken);

        return summary;
    }

    private async Task<List<ProducerCsvRow>> ReadRowsAsync(string csvPath, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(csvPath);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null,
            BadDataFound = null,
            PrepareHeaderForMatch = args => NormalizeHeader(args.Header)
        };

        using var csv = new CsvReader(reader, configuration);
        var rows = csv.GetRecords<ProducerCsvRow>().ToList();
        await Task.CompletedTask.WaitAsync(cancellationToken);
        return rows;
    }

    private static List<MigrationIssue> ValidateRequiredColumns(List<ProducerCsvRow> rows)
    {
        return [];
    }

    private async Task<ImportRowResult> ImportRowAsync(
        ProducerCsvRow row,
        IDictionary<string, Category> categoryCache,
        string mediaRoot,
        int batchId,
        CancellationToken cancellationToken)
    {
        var result = new ImportRowResult();
        var legacyId = Normalize(row.Id);

        if (string.IsNullOrWhiteSpace(legacyId))
        {
            AddIssue(batchId, row, null, "MissingLegacyId", "La fila no contiene id.");
            result.IssuesFound++;
            return result;
        }

        var categoryName = Normalize(row.Categoria);
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            AddIssue(batchId, row, legacyId, "MissingCategory", "La fila no contiene categoria.");
            result.IssuesFound++;
            return result;
        }

        var legacyCategorySlug = Slugify(categoryName);
        if (!PublicCategoryCatalog.TryGetByLegacySlug(legacyCategorySlug, out var publicCategory))
        {
            AddIssue(batchId, row, legacyId, "UnmappedCategory", $"La categoria CSV '{categoryName}' no tiene mapeo publico configurado.");
            result.IssuesFound++;
            return result;
        }

        if (!categoryCache.TryGetValue(publicCategory.Slug, out var category))
        {
            AddIssue(batchId, row, legacyId, "MissingPublicCategory", $"No se encontro la categoria publica '{publicCategory.Slug}'.");
            result.IssuesFound++;
            return result;
        }

        var producer = await dbContext.Producers
            .Include(existing => existing.Images)
                .ThenInclude(image => image.Asset)
            .Include(existing => existing.SocialLinks)
            .Include(existing => existing.ExternalLinks)
            .FirstOrDefaultAsync(existing => existing.LegacyId == legacyId, cancellationToken);

        if (producer is null)
        {
            producer = new Producer
            {
                LegacyId = legacyId,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };
            dbContext.Producers.Add(producer);
        }

        producer.Category = category;
        producer.CategoryId = category.Id;
        producer.Name = FirstNonEmpty(row.Productor, row.Marca, legacyId) ?? legacyId;
        producer.Brand = Normalize(row.Marca);
        producer.Products = Normalize(row.Productos);
        producer.ShortDescription = Normalize(row.Descripcion_Corta);
        producer.LongDescription = Normalize(row.Descripcion_Larga);
        producer.Description = BuildDescription(row);
        producer.Municipality = Normalize(row.Municipio_Publico);
        producer.PhonePublic = NormalizePhone(row.Telefono_Publico);
        var emailValidation = NormalizeEmail(row.Correo_Publico);
        producer.EmailPublic = emailValidation.Value;
        if (emailValidation.HasIssue)
        {
            AddIssue(batchId, row, legacyId, "InvalidEmail", $"Correo inválido: '{row.Correo_Publico}'.");
            result.IssuesFound++;
        }
        producer.WebsiteUrl = NormalizeWebsite(row.Enlace);
        producer.Whatsapp = NormalizePhone(row.Whatsapp);
        producer.DisplayOrder = ParseInt(row.Orden);
        producer.IsActive = ParseBool(row.Activo);
        producer.UpdatedAtUtc = DateTimeOffset.UtcNow;

        result.ExternalLinksRegistered += EnsureExternalLink(producer, "Sitio web", producer.WebsiteUrl, producer.DisplayOrder + 1);
        result.ExternalLinksRegistered += EnsurePhoneLink(producer, producer.PhonePublic, producer.DisplayOrder + 2);
        result.ExternalLinksRegistered += EnsureWhatsappLink(producer, producer.Whatsapp, producer.DisplayOrder + 3);
        result.SocialLinksRegistered += EnsureSocialLink(producer, "Facebook", NormalizeWebsite(row.Facebook), 1);
        result.SocialLinksRegistered += EnsureSocialLink(producer, "Instagram", NormalizeWebsite(row.Instagram), 2);

        if (!string.IsNullOrWhiteSpace(row.X))
        {
            AddIssue(batchId, row, legacyId, "IgnoredX", "La columna X se omite en la importación inicial.");
            result.IssuesFound++;
        }

        var imageImport = await EnsureImagesAsync(producer, row, mediaRoot, legacyId, batchId, cancellationToken);
        result.ImagesRegistered += imageImport.ImagesRegistered;
        result.IssuesFound += imageImport.IssuesFound;

        result.Imported = true;
        return result;
    }

    private async Task<int> EnsurePublicCategoriesAsync(CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var categories = (await dbContext.Categories.ToListAsync(cancellationToken))
            .ToDictionary(category => category.Slug, StringComparer.OrdinalIgnoreCase);
        var aliases = (await dbContext.CategoryAliases.ToListAsync(cancellationToken))
            .ToDictionary(alias => alias.Slug, StringComparer.OrdinalIgnoreCase);
        var publicSlugs = PublicCategoryCatalog.PublicSlugs;
        var legacySlugs = PublicCategoryCatalog.LegacySlugs;
        var created = 0;

        foreach (var publicCategory in PublicCategoryCatalog.Categories)
        {
            if (!categories.TryGetValue(publicCategory.Slug, out var category))
            {
                category = new Category
                {
                    Name = publicCategory.Name,
                    Slug = publicCategory.Slug,
                    Description = null,
                    IsActive = true,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now
                };

                dbContext.Categories.Add(category);
                categories[category.Slug] = category;
                created++;
            }
            else
            {
                category.Name = publicCategory.Name;
                category.IsActive = true;
                category.UpdatedAtUtc = now;
            }

            foreach (var legacySlug in publicCategory.LegacySlugs.Where(legacySlug => !string.Equals(legacySlug, publicCategory.Slug, StringComparison.OrdinalIgnoreCase)))
            {
                if (!aliases.TryGetValue(legacySlug, out var alias))
                {
                    alias = new CategoryAlias
                    {
                        Category = category,
                        Slug = legacySlug,
                        IsActive = true,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now
                    };

                    dbContext.CategoryAliases.Add(alias);
                    aliases[legacySlug] = alias;
                    continue;
                }

                alias.Category = category;
                alias.IsActive = true;
                alias.UpdatedAtUtc = now;
            }
        }

        foreach (var category in categories.Values)
        {
            if (legacySlugs.Contains(category.Slug) && !publicSlugs.Contains(category.Slug))
            {
                category.IsActive = false;
                category.UpdatedAtUtc = now;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    private int EnsureExternalLink(Producer producer, string label, string? url, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return 0;
        }

        if (producer.ExternalLinks.Any(link => string.Equals(link.Label, label, StringComparison.OrdinalIgnoreCase) && string.Equals(link.Url, url, StringComparison.OrdinalIgnoreCase)))
        {
            return 0;
        }

        producer.ExternalLinks.Add(new ProducerExternalLink
        {
            Label = label,
            Url = url,
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        return 1;
    }

    private int EnsurePhoneLink(Producer producer, string? phoneNumber, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return 0;
        }

        var digits = OnlyDigits(phoneNumber);
        if (string.IsNullOrWhiteSpace(digits))
        {
            return 0;
        }

        var url = $"tel:{digits}";
        if (producer.ExternalLinks.Any(link => string.Equals(link.Label, "Teléfono", StringComparison.OrdinalIgnoreCase) && string.Equals(link.Url, url, StringComparison.OrdinalIgnoreCase)))
        {
            return 0;
        }

        producer.ExternalLinks.Add(new ProducerExternalLink
        {
            Label = "Teléfono",
            Url = url,
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        return 1;
    }

    private int EnsureWhatsappLink(Producer producer, string? whatsapp, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(whatsapp))
        {
            return 0;
        }

        var digits = OnlyDigits(whatsapp);
        if (string.IsNullOrWhiteSpace(digits))
        {
            return 0;
        }

        var url = $"https://wa.me/{digits}";
        if (producer.ExternalLinks.Any(link => string.Equals(link.Label, "WhatsApp", StringComparison.OrdinalIgnoreCase) && string.Equals(link.Url, url, StringComparison.OrdinalIgnoreCase)))
        {
            return 0;
        }

        producer.ExternalLinks.Add(new ProducerExternalLink
        {
            Label = "WhatsApp",
            Url = url,
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        return 1;
    }

    private int EnsureSocialLink(Producer producer, string platform, string? url, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return 0;
        }

        if (producer.SocialLinks.Any(link => string.Equals(link.Platform, platform, StringComparison.OrdinalIgnoreCase) && string.Equals(link.Url, url, StringComparison.OrdinalIgnoreCase)))
        {
            return 0;
        }

        producer.SocialLinks.Add(new ProducerSocialLink
        {
            Platform = platform,
            Url = url,
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        return 1;
    }

    private async Task<ImageImportResult> EnsureImagesAsync(
        Producer producer,
        ProducerCsvRow row,
        string mediaRoot,
        string legacyId,
        int batchId,
        CancellationToken cancellationToken)
    {
        var result = new ImageImportResult();
        var values = new[] { row.Imagen2, row.Imagen3, row.Imagen4 };

        for (var index = 0; index < values.Length; index++)
        {
            var rawValue = Normalize(values[index]);
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                continue;
            }

            var fileName = ExtractFileName(rawValue);
            if (ShouldIgnoreGalleryCandidate(fileName))
            {
                continue;
            }

            var relativePath = Path.Combine("media", "imported", legacyId, $"{index + 1}_{fileName}");
            var normalizedRelativePath = relativePath.Replace('\\', '/');
            var absolutePath = Path.Combine(mediaRoot, "imported", legacyId, $"{index + 1}_{fileName}");

            if (producer.Images.Any(image => image.Asset.RelativePath == normalizedRelativePath))
            {
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(absolutePath)!);

            var sourcePath = ResolveSourceImagePath(rawValue, mediaRoot);
            if (sourcePath is not null && File.Exists(sourcePath))
            {
                File.Copy(sourcePath, absolutePath, overwrite: true);
            }
            else
            {
                AddIssue(batchId, row, legacyId, "MissingImageSource", $"No se encontro la imagen real de galeria '{rawValue}'.");
                result.IssuesFound++;
                continue;
            }

            var asset = new Asset
            {
                RelativePath = normalizedRelativePath,
                FileName = fileName,
                AssetKind = "image",
                AltText = producer.Name,
                Title = producer.Name,
                IsActive = true,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };

            var producerImage = new ProducerImage
            {
                Asset = asset,
                AltText = producer.Name,
                Caption = producer.Name,
                DisplayOrder = index + 1,
                IsPrimary = index == 0,
                IsActive = true,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };

            producer.Images.Add(producerImage);
            result.ImagesRegistered++;
        }

        await Task.CompletedTask.WaitAsync(cancellationToken);
        return result;
    }

    private void AddIssue(int batchId, ProducerCsvRow row, string? legacyId, string code, string message)
    {
        dbContext.MigrationIssues.Add(new MigrationIssue
        {
            MigrationBatchId = batchId,
            LegacyId = legacyId,
            Severity = "Warning",
            EntityName = "Producer",
            Code = code,
            Message = message,
            RawData = BuildRawData(row),
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
    }

    private static (string? Value, bool HasIssue) NormalizeEmail(string? email)
    {
        var value = Normalize(email);
        if (string.IsNullOrWhiteSpace(value))
        {
            return (null, false);
        }

        if (value.Contains('@', StringComparison.Ordinal) && value.Count(character => character == '@') == 1)
        {
            try
            {
                _ = new System.Net.Mail.MailAddress(value);
                return (value, false);
            }
            catch
            {
                return (value, true);
            }
        }

        return (value, true);
    }

    private static string? NormalizeWebsite(string? value)
    {
        var normalized = Normalize(value);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        if (Uri.TryCreate(normalized, UriKind.Absolute, out var absoluteUri))
        {
            return absoluteUri.ToString();
        }

        if (Uri.TryCreate($"https://{normalized}", UriKind.Absolute, out absoluteUri))
        {
            return absoluteUri.ToString();
        }

        return normalized;
    }

    private static bool ParseBool(string? value)
    {
        var normalized = Normalize(value)?.ToLowerInvariant();
        return normalized is "1" or "true" or "si" or "sí" or "yes" or "activo";
    }

    private static int ParseInt(string? value)
    {
        var normalized = Normalize(value);
        return int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
    }

    private static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            var normalized = Normalize(value);
            if (!string.IsNullOrWhiteSpace(normalized))
            {
                return normalized;
            }
        }

        return null;
    }

    private static string BuildDescription(ProducerCsvRow row)
    {
        var parts = new List<string?>
        {
            Normalize(row.Descripcion_Corta),
            Normalize(row.Descripcion_Larga)
        };

        return string.Join(Environment.NewLine + Environment.NewLine, parts.Where(part => !string.IsNullOrWhiteSpace(part))!);
    }

    private static string NormalizePhone(string? value)
    {
        return Normalize(value) ?? string.Empty;
    }

    private static string OnlyDigits(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            if (char.IsDigit(character))
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    private static string ExtractFileName(string value)
    {
        var candidate = value;
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            candidate = uri.AbsolutePath;
        }

        candidate = candidate.Replace("\\", "/");
        return Path.GetFileName(candidate);
    }

    private static string Slugify(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        var previousDash = false;

        foreach (var character in normalized)
        {
            var category = char.GetUnicodeCategory(character);
            if (category == System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(char.ToLowerInvariant(character));
                previousDash = false;
                continue;
            }

            if (!previousDash)
            {
                builder.Append('-');
                previousDash = true;
            }
        }

        return builder.ToString().Trim('-');
    }

    private static string NormalizeHeader(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();
        return normalized.Replace(" ", "_").Replace("-", "_");
    }

    private static string BuildRawData(ProducerCsvRow row)
    {
        return string.Join(" | ",
            row.Id,
            row.Categoria,
            row.Productor,
            row.Marca,
            row.Correo_Publico,
            row.Telefono_Publico,
            row.Whatsapp);
    }

    private static string? ResolveSourceImagePath(string rawValue, string mediaRoot)
    {
        if (rawValue.StartsWith("/media/", StringComparison.OrdinalIgnoreCase))
        {
            var wwwroot = Directory.GetParent(mediaRoot)?.FullName;
            if (wwwroot is not null)
            {
                var localPublicPath = Path.Combine(wwwroot, rawValue.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(localPublicPath))
                {
                    return localPublicPath;
                }
            }
        }

        if (Uri.TryCreate(rawValue, UriKind.Absolute, out var uri) && uri.IsFile)
        {
            return uri.LocalPath;
        }

        if (File.Exists(rawValue))
        {
            return rawValue;
        }

        if (rawValue.Contains("/wp-content/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return null;
    }

    private static bool ShouldIgnoreGalleryCandidate(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return true;
        }

        return string.Equals(fileName, "Fondo-gris.png", StringComparison.OrdinalIgnoreCase)
            || PublicCategoryCatalog.IsKnownCategoryBannerFileName(fileName);
    }
}
