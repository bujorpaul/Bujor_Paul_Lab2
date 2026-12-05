using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bujor_Paul_Lab2.Models;

namespace Bujor_Paul_Lab2.Pages.Authors;

public class EditModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public EditModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Author Author { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);
        if (entity is null)
        {
            return NotFound();
        }
        Author = entity;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Author).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Author.Any(e => e.ID == Author.ID))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToPage("./Index");
    }
}
