using DirectorioProductores.Infrastructure;
using DirectorioProductores.Tools.ImportCsv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration["ConnectionStrings:DefaultConnection"]
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CsvProducerImportService>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var importService = scope.ServiceProvider.GetRequiredService<CsvProducerImportService>();
var rootDirectory = Directory.GetCurrentDirectory();
var csvPath = ImportPathResolver.ResolveCsvPath(args, rootDirectory);
var mediaRoot = ImportPathResolver.ResolveMediaRoot(rootDirectory);

await using var dbContext = scope.ServiceProvider.GetRequiredService<DirectorioProductores.Infrastructure.Persistence.ApplicationDbContext>();
await dbContext.Database.MigrateAsync();

var summary = await importService.ImportAsync(csvPath, mediaRoot, CancellationToken.None);

Console.WriteLine($"CSV: {summary.CsvPath}");
Console.WriteLine($"Productores leídos: {summary.RowsRead}");
Console.WriteLine($"Productores importados: {summary.ProducersImported}");
Console.WriteLine($"Categorías creadas: {summary.CategoriesCreated}");
Console.WriteLine($"Imágenes registradas: {summary.ImagesRegistered}");
Console.WriteLine($"Redes sociales registradas: {summary.SocialLinksRegistered}");
Console.WriteLine($"Enlaces externos registrados: {summary.ExternalLinksRegistered}");
Console.WriteLine($"Incidencias encontradas: {summary.IssuesFound}");
Console.WriteLine($"Registros omitidos: {summary.SkippedRecords}");

