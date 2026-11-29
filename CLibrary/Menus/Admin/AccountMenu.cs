using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Admin;

public class AccountMenu(UserAccount me, AuthService auth, AuthScreens screens) : Menu
{
    protected override string Title => "ACCOUNTS";

    protected override Option[] Options =>
    [
        new Option("Show all accounts", () => Input.PrintList(auth.All.Select(a => $"[{a.Id}] {a.Email} | {a.Role}"))),
        new Option("Create another admin", () => screens.Register(UserRole.Admin)),
        new Option("Remove account", Remove)
    ];

    private void Remove()
    {
        int id = Input.ReadInt("Id of the account to remove: ");

        if (id == me.Id)
            Ui.Line("You cannot remove your own account.");
        else
            Ui.Line(auth.Remove(id) ? "Account removed." : "No account with this id.");
    }
}
