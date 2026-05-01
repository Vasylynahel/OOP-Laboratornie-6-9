using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Lab09.Models;

namespace Lab09.Storage
{
    // Інтерфейс сховища студентів (DIP)
    public interface IStudentStorage
    {
        void Save(List<Student> students);
        List<Student> Load();
    }

    // JSON-сховище з резервним копіюванням
    public class JsonStudentStorage : IStudentStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonStudentStorage(string filePath)
        {
            _filePath = filePath;

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            _options.Converters.Add(new StudentJsonConverter());
        }

        public void Save(List<Student> students)
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string backupPath = _filePath + ".bak";
                    File.Copy(_filePath, backupPath, overwrite: true);
                }

                string json = JsonSerializer.Serialize(students, _options);
                File.WriteAllText(_filePath, json);
            }
            catch (IOException ex)
            {
                throw new IOException($"Не вдалося зберегти у {_filePath}: {ex.Message}", ex);
            }
        }

        public List<Student> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Student>();

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Student>();

                var students = JsonSerializer.Deserialize<List<Student>>(json, _options);
                return students ?? new List<Student>();
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Файл {_filePath} має некоректний JSON: {ex.Message}", ex);
            }
        }
    }

    // Конвертер для поліморфної серіалізації Student
    public class StudentJsonConverter : JsonConverter<Student>
    {
        public override Student Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("StudentTypeName", out var typeProperty))
                throw new JsonException("Відсутнє поле StudentTypeName");

            string typeName = typeProperty.GetString();
            string rawJson = root.GetRawText();

            var innerOptions = new JsonSerializerOptions(options);
            innerOptions.Converters.Clear();
            foreach (var c in options.Converters)
                if (!(c is StudentJsonConverter)) innerOptions.Converters.Add(c);

            return typeName switch
            {
                nameof(BachelorStudent) => JsonSerializer.Deserialize<BachelorStudent>(rawJson, innerOptions),
                nameof(MasterStudent) => JsonSerializer.Deserialize<MasterStudent>(rawJson, innerOptions),
                nameof(PhDStudent) => JsonSerializer.Deserialize<PhDStudent>(rawJson, innerOptions),
                nameof(ExchangeStudent) => JsonSerializer.Deserialize<ExchangeStudent>(rawJson, innerOptions),
                _ => throw new JsonException($"Невідомий тип студента: {typeName}")
            };
        }

        public override void Write(Utf8JsonWriter writer, Student value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("StudentTypeName", value.GetType().Name);
            writer.WriteString("Id", value.Id);
            writer.WriteString("Name", value.Name);
            writer.WriteString("Surname", value.Surname);
            writer.WriteNumber("Course", value.Course);

            writer.WritePropertyName("Grades");
            writer.WriteStartArray();
            foreach (var grade in value.Grades)
                writer.WriteNumberValue(grade);
            writer.WriteEndArray();

            writer.WriteEndObject();
        }
    }
}
