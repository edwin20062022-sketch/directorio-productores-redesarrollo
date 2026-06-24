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

        var normalizedLegacyId = id.Trim();
        var producer = await dbContext.Producers
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.LegacyId == normalizedLegacyId && item.IsActive);

        if (producer is null)
        {
            return NotFound();
        }

        return RedirectToPage("/Productores/Index", new { legacyId = producer.LegacyId });
    }
}
