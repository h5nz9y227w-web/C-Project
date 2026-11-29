using CLibrary.Enums;
using CLibrary.Models;
using CLibrary.Storage;

namespace CLibrary.Services;

public class CustomerService : Repository<Customer>
{
    public CustomerService() : base("customers.json") { }

    public List<Customer> SearchByName(string text) => Items
        .Where(c => c.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
        .OrderBy(c => c.Name).ToList();

    public List<Customer> OfType(CustomerType type) => Items
        .Where(c => c.GetRole() == type.ToString()).ToList();
}
