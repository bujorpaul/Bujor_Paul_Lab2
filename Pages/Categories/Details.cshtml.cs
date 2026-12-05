using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bujor_Paul_Lab2.Models;

namespace Bujor_Paul_Lab2.Pages.Categories;

public class DetailsModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public DetailsModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    public Category Category { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);
        if (entity is null)
        {
            return NotFound();
        }
        Category = entity;
        return Page();
    }
}
