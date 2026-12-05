using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bujor_Paul_Lab2.Models;

namespace Bujor_Paul_Lab2.Pages.Publishers;

public class DeleteModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public DeleteModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Publisher Publisher { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
        if (entity is null)
        {
            return NotFound();
        }
        Publisher = entity;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // load the related books so EF sets their foreign key to null instead of failing
        var entity = await _context.Publisher.Include(e => e.Books).FirstOrDefaultAsync(m => m.ID == id);
        if (entity != null)
        {
            _context.Publisher.Remove(entity);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
