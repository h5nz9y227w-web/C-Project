using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Admin;

public class BookMenu(BookService books) : Menu
{
    protected override string Title => "BOOKS";

    protected override Option[] Options =>
    [
        new Option("Show all books", ShowAll),
        new Option("Add book", Add),
        new Option("Remove book", Remove),
        .. BookFilters.For(books)
    ];

    private void ShowAll()
    {
        Input.PrintList(books.All);
        Ui.Line($"Total: {books.Count} books, available: {books.Available().Count}");
    }

    private void Add()
    {
        var book = new Book
        {
            Title = Input.ReadText("Title: "),
            Author = Input.ReadText("Author: "),
            Price = Input.ReadDecimal("Price: "),
            Quantity = Input.ReadInt("Quantity: ", 0),
            Category = Input.ReadEnum<BookCategory>("Category: ")
        };

        Ui.Line(books.TryAdd(book) ? "Book added." : "This book already exists.");
    }

    private void Remove()
    {
        bool removed = books.Remove(Input.ReadInt("Id of the book to remove: "));
        Ui.Line(removed ? "Book removed." : "No book with this id.");
    }
}
