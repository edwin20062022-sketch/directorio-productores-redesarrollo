using DirectorioProductores.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DirectorioProductores.Web.Pages.Productores;

public class ProducerIndexModel(PublicSiteDataService publicSiteDataService) : PageModel
{
    public ProducerDetailViewModel? ViewModel { get; private set; }

    public async Task<IActionResult> OnGetAsync(string producerId)
    {
        ViewModel = await publicSiteDataService.GetProducerAsync(producerId);
        return ViewModel is null ? NotFound() : Page();
    }
}
