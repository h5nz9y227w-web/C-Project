using System.Security.Cryptography;
using System.Text;
using CLibrary.Enums;
using CLibrary.Helpers;
using CLibrary.Models;
using CLibrary.Storage;

namespace CLibrary.Services;

public class AuthService : Repository<UserAccount>
{
    private static readonly TimeSpan SessionLength = TimeSpan.FromDays(30);

    private static string SessionFile => DataPaths.Text("session.txt");

    public AuthService() : base("users.json") { }

    public bool HasAdmin => Items.Any(u => u.Role == UserRole.Admin);

    public UserAccount? FindByEmail(string email) =>
        Items.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));

    public UserAccount? Create(string email, string password, UserRole role, int? customerId = null)
    {
        if (FindByEmail(email) != null)
            return null;

        var account = new UserAccount
        {
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            CustomerId = customerId,
            CreatedAt = DateTime.UtcNow
        };

        Add(account);
        return account;
    }

    public UserAccount? CheckPassword(string email, string password)
    {
        UserAccount? user = FindByEmail(email);
        return user != null && PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public void RemoveForCustomer(int customerId)
    {
        Items.RemoveAll(u => u.CustomerId == customerId);
        Save();
    }

    public void RememberLogin(UserAccount user)
    {
        string token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        user.SessionHash = HashToken(token);
        user.SessionExpires = DateTime.UtcNow + SessionLength;
        Save();

        File.WriteAllText(SessionFile, user.Email + "\n" + token);
    }

    public UserAccount? RestoreLogin()
    {
        if (!File.Exists(SessionFile))
            return null;

        string[] lines = File.ReadAllLines(SessionFile);
        if (lines.Length < 2)
            return null;

        UserAccount? user = FindByEmail(lines[0]);
        bool valid = user != null && user.SessionExpires > DateTime.UtcNow && user.SessionHash == HashToken(lines[1]);

        return valid ? user : null;
    }

    public void Logout(UserAccount user)
    {
        user.SessionHash = "";
        Save();
        File.Delete(SessionFile);
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
