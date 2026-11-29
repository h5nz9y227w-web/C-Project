namespace CLibrary.Storage;

public static class DataPaths
{
    private static readonly string Root = FindRoot();

    public static string Json(string fileName) => InFolder("Json", fileName);

    public static string Text(string fileName) => InFolder("Text", fileName);

    private static string InFolder(string folder, string fileName)
    {
        string dir = Path.Combine(Root, "Data", folder);
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, fileName);
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "CLibrary.csproj")))
                return dir.FullName;
        }

        return AppContext.BaseDirectory;
    }
}
