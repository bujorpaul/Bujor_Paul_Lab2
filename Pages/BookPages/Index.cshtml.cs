using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bujor_Paul_Lab2.Models;

namespace Bujor_Paul_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Bujor_Paul_Lab2Context _context;

    public IndexModel(Bujor_Paul_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;
    public BookData BookD { get; set; } = default!;
    public int BookID { get; set; }
    public int CategoryID { get; set; }

    public string TitleSort { get; set; }
    public string AuthorSort { get; set; }
    public string CurrentSort { get; set; }
    public string CurrentFilter { get; set; }

    public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
    {
        BookD = new BookData();

        // clicking a column header switches between ascending and descending
        TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";
        CurrentSort = sortOrder;
        CurrentFilter = searchString;

        BookD.Books = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .ToListAsync();

        if (!String.IsNullOrEmpty(searchString))
        {
            BookD.Books = BookD.Books.Where(s =>
                s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                || (s.Author != null
                    && (s.Author.FirstName.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                        || s.Author.LastName.Contains(searchString, StringComparison.OrdinalIgnoreCase))));
        }

        if (id != null)
        {
            BookID = id.Value;
            Book book = BookD.Books
                .Where(i => i.ID == id.Value).Single();
            BookD.Categories = book.BookCategories.Select(s => s.Category);
        }

        // books without an author sort as an empty name
        switch (sortOrder)
        {
            case "title_desc":
                BookD.Books = BookD.Books.OrderByDescending(s => s.Title);
                break;
            case "author_desc":
                BookD.Books = BookD.Books.OrderByDescending(s => s.Author?.FullName ?? "");
                break;
            case "author":
                BookD.Books = BookD.Books.OrderBy(s => s.Author?.FullName ?? "");
                break;
            default:
                BookD.Books = BookD.Books.OrderBy(s => s.Title);
                break;
        }
    }
}
