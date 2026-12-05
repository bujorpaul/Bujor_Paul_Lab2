using Bujor_Paul_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bujor_Paul_Lab2.Pages.BookPages;

public class CreateModel : BookCategoriesPageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public CreateModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        PopulateDropDowns();

        var book = new Book();
        book.BookCategories = new List<BookCategory>();
        PopulateAssignedCategoryData(_context, book);

        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
    {
        var newBook = new Book();
        newBook.BookCategories = new List<BookCategory>();
        if (selectedCategories != null)
        {
            foreach (var cat in selectedCategories)
            {
                var catToAdd = new BookCategory
                {
                    CategoryID = int.Parse(cat)
                };
                newBook.BookCategories.Add(catToAdd);
            }
        }

        if (!ModelState.IsValid)
        {
            // show the form again, keeping the chosen author, publisher and categories
            PopulateDropDowns();
            PopulateAssignedCategoryData(_context, newBook);
            return Page();
        }

        Book.BookCategories = newBook.BookCategories;
        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private void PopulateDropDowns()
    {
        // FullName is a property of the Author class (see Models/Author.cs)
        ViewData["AuthorID"] = new SelectList(
            _context.Author.OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToList(),
            "ID", "FullName");
        ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
    }
}
