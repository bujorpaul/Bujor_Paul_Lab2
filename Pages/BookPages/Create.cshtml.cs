using Bujor_Paul_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bujor_Paul_Lab2.Pages.BookPages;

public class CreateModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public CreateModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        PopulateDropDowns();
        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            PopulateDropDowns();
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private void PopulateDropDowns()
    {
        ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
        ViewData["AuthorID"] = new SelectList(
            _context.Set<Author>().OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToList(),
            "ID", "FullName");
    }
}
