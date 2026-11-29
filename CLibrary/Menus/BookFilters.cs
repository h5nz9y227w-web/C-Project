using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Services;

namespace CLibrary.Menus;

public static class BookFilters
{
    public static Option[] For(BookService books) =>
    [
        new Option("Search by title or author", () => Input.PrintList(books.Search(Input.ReadText("Search: ")))),
        new Option("Show available books", () => Input.PrintList(books.Available())),
        new Option("Show books cheaper than...", () => Input.PrintList(books.CheaperThan(Input.ReadDecimal("Max price: ")))),
        new Option("Show books sorted by title", () => Input.PrintList(books.SortedByTitle())),
        new Option("Show books by category", () => Input.PrintList(books.InCategory(Input.ReadEnum<BookCategory>("Category: "))))
    ];
}
