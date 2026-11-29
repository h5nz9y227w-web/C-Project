using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Services;

namespace CLibrary.Menus.Admin;

public class OrderMenu(OrderService orders, BookService books, CustomerService customers) : Menu
{
    protected override string Title => "ORDERS";

    protected override Option[] Options =>
    [
        new Option("Make new order", Place),
        new Option("Show all orders", ShowAll),
        new Option("Show orders of one customer", ShowOfCustomer),
        new Option("Show orders by status", () => Input.PrintList(orders.WithStatus(Input.ReadEnum<OrderStatus>("Status: ")))),
        new Option("Change order status", ChangeStatus),
        new Option("Show total income", () => Ui.Line($"Total income: {orders.TotalIncome():F2} GEL")),
        new Option("Income last 30 days: oldest to newest", () => IncomeReport(false)),
        new Option("Income last 30 days: newest to oldest", () => IncomeReport(true))
    ];

    private void Place()
    {
        Input.PrintList(customers.All);
        int customerId = Input.ReadInt("Customer id: ");

        Input.PrintList(books.Available());
        int bookId = Input.ReadInt("Book id: ");
        int quantity = Input.ReadInt("How many copies: ");

        Order? order = orders.Place(customerId, bookId, quantity, out string error);
        Ui.Line(order == null ? error : $"Order created:\n{order}");
    }

    private void ShowAll()
    {
        Input.PrintList(orders.Newest());
        Ui.Line($"Total: {orders.Count} orders");
    }

    private void ShowOfCustomer()
    {
        Input.PrintList(customers.All);
        Input.PrintList(orders.OfCustomer(Input.ReadInt("Customer id: ")));
    }

    private void ChangeStatus()
    {
        Input.PrintList(orders.Newest());
        int id = Input.ReadInt("Order id: ");
        OrderStatus status = Input.ReadEnum<OrderStatus>("New status: ");

        Ui.Line(orders.ChangeStatus(id, status)
            ? "Status changed."
            : "Order not found, or this change is not allowed.");
    }

    private void IncomeReport(bool newestFirst)
    {
        List<Order> list = orders.IncomeLastDays(30, newestFirst);

        if (list.Count == 0)
        {
            Ui.Line("No income in the last 30 days.");
            return;
        }

        Ui.Block(list.Select(o =>
            $"{o.OrderDate:yyyy-MM-dd HH:mm:ss} | #{o.Id} | {o.CustomerName} | {o.TotalPrice:F2} GEL"));

        Ui.Line();
        Ui.Line($"Total income: {list.Sum(o => o.TotalPrice):F2} GEL");
    }
}
