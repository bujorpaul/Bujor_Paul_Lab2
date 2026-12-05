using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bujor_Paul_Lab2.Models;

namespace Bujor_Paul_Lab2.Pages.Categories;

public class EditModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public EditModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Category).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Category.Any(e => e.ID == Category.ID))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToPage("./Index");
    }
}
