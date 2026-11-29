using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Admin;

public class CustomerMenu(CustomerService customers, AuthService auth) : Menu
{
    protected override string Title => "CUSTOMERS";

    protected override Option[] Options =>
    [
        new Option("Show all customers", ShowAll),
        new Option("Add customer", Add),
        new Option("Remove customer", Remove),
        new Option("Search by name", () => Input.PrintList(customers.SearchByName(Input.ReadText("Name: ")))),
        new Option("Show by type", () => Input.PrintList(customers.OfType(Input.ReadEnum<CustomerType>("Type: "))))
    ];

    private void ShowAll()
    {
        Input.PrintList(customers.All);
        Ui.Line($"Total: {customers.Count} customers");
    }

    private void Add()
    {
        CustomerType type = Input.ReadEnum<CustomerType>("Type: ");
        string name = Input.ReadText("Name: ");
        string phone = Input.ReadText("Phone: ");

        Customer customer = type switch
        {
            CustomerType.Student => new Student { Name = name, Phone = phone, School = Input.ReadText("School: ") },
            CustomerType.Teacher => new Teacher { Name = name, Phone = phone, Subject = Input.ReadText("Subject: ") },
            _ => new Customer { Name = name, Phone = phone }
        };

        customers.Add(customer);
        Ui.Line("Customer added.");
    }

    private void Remove()
    {
        int id = Input.ReadInt("Id of the customer to remove: ");

        if (customers.Remove(id))
        {
            auth.RemoveForCustomer(id);
            Ui.Line("Customer and their login account removed.");
        }
        else
        {
            Ui.Line("No customer with this id.");
        }
    }
}
