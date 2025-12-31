using System.Text.Json;

namespace Quanlynhatro.Services;

public class JsonService<T>
{
    private readonly string _filePath;

    public JsonService(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
    }

    public List<T> Load()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new();
    }

    public void Save(List<T> data)
    {
        var json = JsonSerializer.Serialize(data,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}
