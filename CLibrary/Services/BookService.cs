using CLibrary.Enums;
using CLibrary.Models;
using CLibrary.Storage;

namespace CLibrary.Services;

public class BookService : Repository<Book>
{
    public BookService() : base("books.json")
    {
        if (Count == 0)
        {
            TryAdd(new Book { Title = "ვეფხისტყაოსანი", Author = "შოთა რუსთაველი", Price = 25, Quantity = 5, Category = BookCategory.Fiction });
            TryAdd(new Book { Title = "Clean Code", Author = "Robert Martin", Price = 65.5m, Quantity = 3, Category = BookCategory.Technology });
            TryAdd(new Book { Title = "A Brief History of Time", Author = "Stephen Hawking", Price = 40, Quantity = 4, Category = BookCategory.Science });
            TryAdd(new Book { Title = "The Little Prince", Author = "Antoine de Saint-Exupery", Price = 18.9m, Quantity = 0, Category = BookCategory.Children });
        }
    }

    public bool TryAdd(Book book)
    {
        bool exists = Items.Any(b => Same(b.Title, book.Title) && Same(b.Author, book.Author));
        if (exists)
            return false;

        Add(book);
        return true;
    }

    public List<Book> Search(string text) => Items
        .Where(b => Has(b.Title, text) || Has(b.Author, text))
        .OrderBy(b => b.Title).ToList();

    public List<Book> Available() => Items.Where(b => b.IsAvailable).ToList();

    public List<Book> CheaperThan(decimal maxPrice) => Items
        .Where(b => b.Price < maxPrice)
        .OrderBy(b => b.Price).ToList();

    public List<Book> InCategory(BookCategory category) => Items.Where(b => b.Category == category).ToList();

    public List<Book> SortedByTitle() => Items.OrderBy(b => b.Title).ToList();

    public bool TakeFromStock(int bookId, int amount)
    {
        Book? book = Get(bookId);
        if (book == null || book.Quantity < amount)
            return false;

        book.Quantity -= amount;
        Save();
        return true;
    }

    public void ReturnToStock(int bookId, int amount)
    {
        Book? book = Get(bookId);
        if (book == null)
            return;

        book.Quantity += amount;
        Save();
    }

    private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    private static bool Has(string text, string part) => text.Contains(part, StringComparison.OrdinalIgnoreCase);
}
