using DirectorioProductores.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DirectorioProductores.Web.Pages.Categorias;

public class CategoryIndexModel(PublicSiteDataService publicSiteDataService) : PageModel
{
    public CategoryPageViewModel? ViewModel { get; private set; }

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        ViewModel = await publicSiteDataService.GetCategoryAsync(slug);
        return ViewModel is null ? NotFound() : Page();
    }
}