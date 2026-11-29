using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus;

public class AuthScreens(AuthService auth, CustomerService customers)
{
    public UserAccount? SignIn()
    {
        Console.Clear();
        Ui.Line("===== SIGN IN =====");

        UserAccount? user = null;
        for (int attempt = 1; attempt <= 3 && user == null; attempt++)
        {
            string email = Input.ReadText("Gmail: ");
            user = auth.CheckPassword(email, Input.ReadPassword("Password: "));

            if (user == null)
                Ui.Line("Wrong Gmail or password.");
        }

        if (user == null)
            Ui.Line("Too many failed attempts.");

        return user;
    }

    public UserAccount? Register(UserRole role)
    {
        Console.Clear();
        Ui.Line(role == UserRole.Customer ? "===== NEW ADMIN =====" : "===== REGISTER =====");

        string email = Input.ReadText("Gmail: ").ToLowerInvariant();
        if (!Validator.IsGmail(email))
        {
            Ui.Line("Please write a valid Gmail address, like name@gmail.com");
            return null;
        }

        if (auth.FindByEmail(email) != null)
        {
            Ui.Line("This Gmail is already registered.");
            return null;
        }

        Ui.Line("Password: at least 8 characters with an uppercase letter, a lowercase letter and a digit.");
        string password = Input.ReadPassword("Password: ");
        string? problem = Validator.PasswordProblem(password);
        if (problem != null)
        {
            Ui.Line(problem);
            return null;
        }

        if (password != Input.ReadPassword("Repeat password: "))
        {
            Ui.Line("Passwords do not match.");
            return null;
        }

        int? customerId = null;
        if (role == UserRole.Customer)
        {
            var customer = new Customer
            {
                Name = Input.ReadText("Full name: "),
                Phone = Input.ReadText("Phone: ")
            };
            customers.Add(customer);
            customerId = customer.Id;
        }

        Ui.Line("Account created.");
        return auth.Create(email, password, role, customerId);
    }
}
