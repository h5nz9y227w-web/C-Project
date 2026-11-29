using System.Globalization;
using System.Text;

namespace CLibrary.Helpers;

public static class Input
{
    public static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line == null)
            Environment.Exit(0);

        return line;
    }

    public static string ReadText(string message)
    {
        while (true)
        {
            Ui.Write(message);
            string text = ReadLine().Trim();
            if (text != "")
                return text;

            Ui.Line("This cannot be empty.");
        }
    }

    public static int ReadInt(string message, int min = int.MinValue)
    {
        while (true)
        {
            Ui.Write(message);
            if (!int.TryParse(ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                Ui.Line("Please write a whole number.");
            else if (number < min)
                Ui.Line($"The number must be at least {min}.");
            else
                return number;
        }
    }

    public static decimal ReadDecimal(string message, decimal min = 0)
    {
        while (true)
        {
            Ui.Write(message);
            string text = ReadLine().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal number))
                Ui.Line("Please write a number, for example 12.5");
            else if (number < min)
                Ui.Line($"The number must be at least {min}.");
            else
                return number;
        }
    }

    public static T ReadEnum<T>(string message) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();

        Ui.Block(values.Select((v, i) => $"{i + 1}. {v}"));

        while (true)
        {
            int number = ReadInt(message);
            if (number >= 1 && number <= values.Length)
                return values[number - 1];

            Ui.Line("Wrong number, try again.");
        }
    }

    public static string ReadPassword(string message)
    {
        Ui.Write(message);
        var password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }

        Console.WriteLine();
        return password.ToString();
    }

    public static void Pause()
    {
        Ui.Write("\nPress Enter to continue...");
        ReadLine();
    }

    public static void PrintList<T>(IEnumerable<T> items)
    {
        List<string> lines = items.Select(i => i?.ToString() ?? "").ToList();

        if (lines.Count == 0)
            Ui.Line("Nothing found.");
        else
            Ui.Block(lines);
    }
}
