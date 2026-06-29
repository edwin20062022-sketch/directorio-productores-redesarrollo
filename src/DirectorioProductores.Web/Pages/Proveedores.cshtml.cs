using DirectorioProductores.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DirectorioProductores.Web.Pages;

public class ProveedoresModel(PublicSiteDataService publicSiteDataService) : PageModel
{
    public ProveedoresPageViewModel ViewModel { get; private set; } = new();

    public async Task OnGetAsync([FromQuery] string? q)
    {
        ViewModel = await publicSiteDataService.GetProveedoresAsync(q);
    }
}
