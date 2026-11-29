using CLibrary.Enums;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Admin;

public class AdminMenu : Menu
{
    private readonly Option[] _options;

    public AdminMenu(
        UserAccount user,
        AuthService auth,
        AuthScreens screens,
        BookService books,
        CustomerService customers,
        OrderService orders)
    {
        if (user.Role != UserRole.Admin)
            throw new UnauthorizedAccessException("Only an admin can open the admin menu.");

        _options =
        [
            new Option("Books", new BookMenu(books).Run),
            new Option("Customers", new CustomerMenu(customers, auth).Run),
            new Option("Orders", new OrderMenu(orders, books, customers).Run),
            new Option("Accounts", new AccountMenu(user, auth, screens).Run)
        ];
    }

    protected override string Title => "ADMIN";

    protected override Option[] Options => _options;

    protected override string BackLabel => "Logout";

    protected override bool PauseAfterChoice => false;
}
