using CLibrary.Enums;
using CLibrary.Models;
using CLibrary.Storage;

namespace CLibrary.Services;

public class OrderService : Repository<Order>
{
    private readonly BookService _books;
    private readonly CustomerService _customers;

    public OrderService(BookService books, CustomerService customers) : base("orders.json")
    {
        _books = books;
        _customers = customers;
    }

    public Order? Place(int customerId, int bookId, int quantity, out string error)
    {
        Customer? customer = _customers.Get(customerId);
        Book? book = _books.Get(bookId);
        error = "";

        if (quantity <= 0)
            error = "Quantity must be more than 0.";
        else if (customer == null)
            error = "Customer not found.";
        else if (book == null)
            error = "Book not found.";
        else if (!_books.TakeFromStock(bookId, quantity))
            error = "Not enough copies in stock.";
        else
        {
            decimal total = book.Price * quantity * (1 - customer.GetDiscountPercent() / 100);

            var order = new Order
            {
                CustomerId = customer.Id,
                CustomerName = customer.Name,
                BookId = book.Id,
                BookTitle = book.Title,
                Quantity = quantity,
                TotalPrice = Math.Round(total, 2, MidpointRounding.AwayFromZero),
                Status = OrderStatus.Pending,
                OrderDate = DateTime.Now
            };

            Add(order);
            return order;
        }

        return null;
    }

    public bool ChangeStatus(int orderId, OrderStatus newStatus)
    {
        Order? order = Get(orderId);
        if (order == null || !CanChange(order.Status, newStatus))
            return false;

        order.Status = newStatus;

        Book? book = _books.Get(order.BookId);
        if (newStatus == OrderStatus.Cancelled && book != null && book.Title == order.BookTitle)
            _books.ReturnToStock(book.Id, order.Quantity);

        Save();
        return true;
    }

    public List<Order> Newest() => Items.OrderByDescending(o => o.OrderDate).ToList();

    public List<Order> OfCustomer(int customerId) => Newest().Where(o => o.CustomerId == customerId).ToList();

    public List<Order> WithStatus(OrderStatus status) => Newest().Where(o => o.Status == status).ToList();

    public decimal TotalIncome() => Items.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalPrice);

    public List<Order> IncomeLastDays(int days, bool newestFirst)
    {
        DateTime from = DateTime.Now.AddDays(-days);

        IEnumerable<Order> query = Items
            .Where(o => o.Status != OrderStatus.Cancelled && o.OrderDate >= from);

        return newestFirst
            ? query.OrderByDescending(o => o.OrderDate).ToList()
            : query.OrderBy(o => o.OrderDate).ToList();
    }

    private static bool CanChange(OrderStatus from, OrderStatus to) => from switch
    {
        OrderStatus.Pending => to != OrderStatus.Pending,
        OrderStatus.Shipped => to is OrderStatus.Delivered or OrderStatus.Cancelled,
        _ => false
    };
}
