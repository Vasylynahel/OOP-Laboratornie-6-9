using System.Text.Json;

namespace Lab07;

// Високий рівень: реалізація збереження у JSON-файл
public class JsonFileBookStorage : IBookStorage
{
    private readonly string _filePath;

    public JsonFileBookStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Book> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Book>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка читання файлу: {ex.Message}");
            return new List<Book>();
        }
    }

    public void Save(List<Book> books)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(books, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка збереження файлу: {ex.Message}");
        }
    }
}
