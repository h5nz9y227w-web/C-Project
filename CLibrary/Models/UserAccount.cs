using CLibrary.Enums;

namespace CLibrary.Models;

public class UserAccount : Entity
{
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public int? CustomerId { get; set; }
    public DateTime CreatedAt { get; set; }

    public string SessionHash { get; set; } = "";
    public DateTime SessionExpires { get; set; }
}
