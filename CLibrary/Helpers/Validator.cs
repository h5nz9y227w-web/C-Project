using System.Net.Mail;

namespace CLibrary.Helpers;

public static class Validator
{
    public static bool IsGmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email && address.Host.Equals("gmail.com", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static string? PasswordProblem(string password)
    {
        if (password.Length < 8)
            return "Password must be at least 8 characters.";
        if (!password.Any(char.IsUpper) || !password.Any(char.IsLower))
            return "Password needs an uppercase and a lowercase letter.";
        if (!password.Any(char.IsDigit))
            return "Password needs at least one digit.";

        return null;
    }
}
