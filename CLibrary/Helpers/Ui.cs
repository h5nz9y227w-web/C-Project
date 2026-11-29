namespace CLibrary.Helpers;

public static class Ui
{
    private static int Width
    {
        get
        {
            try { return Console.WindowWidth; }
            catch (IOException) { return 80; }
        }
    }

    private static string Margin(int textLength) => new string(' ', Math.Max(0, (Width - textLength) / 2));

    public static void Line(string text = "")
    {
        foreach (string line in text.Split('\n'))
            Console.WriteLine(Margin(line.Length) + line);
    }

    public static void Write(string text) => Console.Write(Margin(text.Length) + text);

    public static void Block(IEnumerable<string> lines)
    {
        List<string> list = lines.ToList();
        if (list.Count == 0)
            return;

        string margin = Margin(list.Max(l => l.Length));
        foreach (string line in list)
            Console.WriteLine(margin + line);
    }
}
