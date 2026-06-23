using Microsoft.AspNetCore.Mvc.RazorPages;
using DirectorioProductores.Web.Services;

namespace DirectorioProductores.Web.Pages;

public class IndexModel(PublicSiteDataService publicSiteDataService) : PageModel
{
    public HomePageViewModel ViewModel { get; private set; } = new();

    public async Task OnGetAsync()
    {
        ViewModel = await publicSiteDataService.GetHomeAsync();
    }
}
