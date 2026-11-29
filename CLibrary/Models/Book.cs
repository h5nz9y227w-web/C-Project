using System.Text.Json.Serialization;
using CLibrary.Enums;

namespace CLibrary.Models;

public class Book : Entity
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public BookCategory Category { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    [JsonIgnore]
    public bool IsAvailable => Quantity > 0;

    public override string ToString() =>
        $"[{Id}] {Title} - {Author} | {Category} | {Price:F2} GEL | " +
        (IsAvailable ? $"In stock: {Quantity}" : "Out of stock");
}
