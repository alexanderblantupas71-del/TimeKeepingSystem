using System.Text.Json;
namespace Timekeeping.DAL;

// Reads and writes a list of anything to a JSON file.
// Employees and time entries both use this, so both files look the same.
public class JsonStore<T>
{
    private readonly string _file;

    public JsonStore(string file)
    {
        _file = file;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        if (!File.Exists(file)) File.WriteAllText(file, "[]");   // start with an empty list
    }

    public List<T> Load() =>
        JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_file)) ?? new List<T>();

    public void Save(List<T> items) =>
        File.WriteAllText(_file, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
}
