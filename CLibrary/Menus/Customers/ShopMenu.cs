using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Customers;

public class ShopMenu : Menu
{
    private readonly int _customerId;
    private readonly BookService _books;
    private readonly OrderService _orders;

    public ShopMenu(UserAccount user, BookService books, OrderService orders)
    {
        if (user.Role != UserRole.Customer || user.CustomerId == null)
            throw new UnauthorizedAccessException("This menu is for customer accounts.");

        _customerId = user.CustomerId.Value;
        _books = books;
        _orders = orders;
    }

    protected override string Title => "BOOK SHOP";

    protected override string BackLabel => "Logout";

    protected override Option[] Options =>
    [
        .. BookFilters.For(_books),
        new Option("Order a book", PlaceOrder),
        new Option("My orders", () => Input.PrintList(_orders.OfCustomer(_customerId)))
    ];

    private void PlaceOrder()
    {
        Input.PrintList(_books.Available());
        int bookId = Input.ReadInt("Book id: ");
        int quantity = Input.ReadInt("How many copies: ", 1);

        Order? order = _orders.Place(_customerId, bookId, quantity, out string error);
        Ui.Line(order == null ? error : $"Order created:\n{order}");
    }
}
