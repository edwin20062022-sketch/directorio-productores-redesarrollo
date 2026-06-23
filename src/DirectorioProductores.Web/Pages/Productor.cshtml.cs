using DirectorioProductores.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Web.Pages;

public class ProducerLegacyRedirectModel(ApplicationDbContext dbContext) : PageModel
{
    public async Task<IActionResult> OnGetAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        if (string.Equals(id, "prod-001", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToPage("/Productores/Index", new { legacyId = "prod-001" });
        }

        var producer = await dbContext.Producers
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.LegacyId == id);

        if (producer is null)
        {
            return NotFound();
        }

        return RedirectToPage("/Productores/Index", new { legacyId = producer.LegacyId });
    }
}