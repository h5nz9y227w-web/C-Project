using CLibrary.Enums;

namespace CLibrary.Models;

public class Order : Entity
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }

    public override string ToString() =>
        $"[{Id}] {CustomerName} ordered {Quantity} x {BookTitle} | {TotalPrice:F2} GEL | {Status} | {OrderDate:yyyy-MM-dd HH:mm}";
}
