using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Menus.Admin;
using CLibrary.Menus.Customers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus;

public class WelcomeMenu(
    AuthService auth,
    AuthScreens screens,
    BookService books,
    CustomerService customers,
    OrderService orders) : Menu
{
    protected override string Title => "CLIBRARY";

    protected override string BackLabel => "Exit";

    protected override bool PauseAfterChoice => false;

    protected override Option[] Options =>
    [
        new Option("Sign in", () => Enter(screens.SignIn())),
        new Option("Register", () => Enter(screens.Register(UserRole.Customer)))
    ];

    public void Start()
    {
        UserAccount? user = auth.HasAdmin ? auth.RestoreLogin() : CreateFirstAdmin();

        if (user != null)
            Enter(user);

        Run();
    }

    private UserAccount? CreateFirstAdmin()
    {
        Ui.Line("There is no administrator yet. Create the first one.\n");

        UserAccount? admin = screens.Register(UserRole.Admin);
        if (admin == null)
            Input.Pause();

        return admin;
    }

    private void Enter(UserAccount? user)
    {
        if (user == null)
        {
            Input.Pause();
            return;
        }

        auth.RememberLogin(user);
        OpenDashboard(user);
    }

    private void OpenDashboard(UserAccount user)
    {
        Menu dashboard = user.Role == UserRole.Admin
            ? new AdminMenu(user, auth, screens, books, customers, orders)
            : new ShopMenu(user, books, orders);

        dashboard.Run();
        auth.Logout(user);
    }
}
