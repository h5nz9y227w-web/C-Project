using CLibrary.Helpers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CLibrary.Storage;

public class JsonStore<T>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _path;

    public JsonStore(string fileName) => _path = DataPaths.Json(fileName);

    public List<T> Load()
    {
        if (!File.Exists(_path))
            return new List<T>();

        try
        {
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_path), Options) ?? new List<T>();
        }
        catch (JsonException)
        {
            File.Copy(_path, _path + ".broken", true);
            Ui.Line($"{Path.GetFileName(_path)} is damaged. A copy was kept as {Path.GetFileName(_path)}.broken");
            return new List<T>();
        }
    }

    public void Save(List<T> items)
    {
        string temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(items, Options));
        File.Move(temp, _path, true);
    }
}
