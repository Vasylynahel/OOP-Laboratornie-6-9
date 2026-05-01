using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Lab07.Models;

namespace Lab07.Storage
{
    // Абстракція сховища книг (DIP)
    public interface IBookStorage
    {
        void Save(List<Book> books);
        List<Book> Load();
    }

    // JSON-реалізація сховища
    public class JsonFileBookStorage : IBookStorage
    {
        private readonly string _filePath;

        public JsonFileBookStorage(string filePath)
        {
            _filePath = filePath;
        }

        public void Save(List<Book> books)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    // Кирилиця зберігається як є
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string json = JsonSerializer.Serialize(books, options);
                File.WriteAllText(_filePath, json);
            }
            catch (IOException ex)
            {
                throw new IOException($"Не вдалося зберегти у файл {_filePath}: {ex.Message}", ex);
            }
        }

        public List<Book> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Book>();

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Book>();

                var books = JsonSerializer.Deserialize<List<Book>>(json);
                return books ?? new List<Book>();
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Файл {_filePath} має некоректний JSON-формат: {ex.Message}", ex);
            }
        }
    }
}
