using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Lab08.Models;

namespace Lab08.Storage
{
    // Інтерфейс сховища замовлень (DIP)
    public interface IOrderStorage
    {
        void Save(List<Order> orders);
        List<Order> Load();
    }

    // JSON-сховище з поліморфною серіалізацією
    public class JsonOrderStorage : IOrderStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonOrderStorage(string filePath)
        {
            _filePath = filePath;

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            _options.Converters.Add(new OrderJsonConverter());
        }

        public void Save(List<Order> orders)
        {
            try
            {
                string json = JsonSerializer.Serialize(orders, _options);
                File.WriteAllText(_filePath, json);
            }
            catch (IOException ex)
            {
                throw new IOException($"Не вдалося зберегти у {_filePath}: {ex.Message}", ex);
            }
        }

        public List<Order> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Order>();

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Order>();

                var orders = JsonSerializer.Deserialize<List<Order>>(json, _options);
                return orders ?? new List<Order>();
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Файл {_filePath} має некоректний JSON: {ex.Message}", ex);
            }
        }
    }

    // Конвертер для поліморфної серіалізації Order
    public class OrderJsonConverter : JsonConverter<Order>
    {
        public override Order Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("OrderTypeName", out var typeProperty))
                throw new JsonException("Відсутнє поле OrderTypeName");

            string typeName = typeProperty.GetString();
            string rawJson = root.GetRawText();

            // Без рекурсії конвертера
            var innerOptions = new JsonSerializerOptions(options);
            innerOptions.Converters.Clear();
            foreach (var c in options.Converters)
                if (!(c is OrderJsonConverter)) innerOptions.Converters.Add(c);

            return typeName switch
            {
                nameof(StandardOrder) => JsonSerializer.Deserialize<StandardOrder>(rawJson, innerOptions),
                nameof(ExpressOrder) => JsonSerializer.Deserialize<ExpressOrder>(rawJson, innerOptions),
                nameof(WholesaleOrder) => JsonSerializer.Deserialize<WholesaleOrder>(rawJson, innerOptions),
                nameof(GiftOrder) => JsonSerializer.Deserialize<GiftOrder>(rawJson, innerOptions),
                _ => throw new JsonException($"Невідомий тип замовлення: {typeName}")
            };
        }

        public override void Write(Utf8JsonWriter writer, Order value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("OrderTypeName", value.GetType().Name);
            writer.WriteString("OrderId", value.OrderId);
            writer.WriteString("OrderDate", value.OrderDate.ToString("o")); // ISO 8601
            writer.WriteNumber("TotalAmount", value.TotalAmount);

            writer.WritePropertyName("Items");
            writer.WriteStartArray();
            foreach (var item in value.Items)
            {
                writer.WriteStartObject();
                writer.WriteString("Name", item.Name);
                writer.WriteNumber("Price", item.Price);
                writer.WriteNumber("Quantity", item.Quantity);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();

            writer.WriteEndObject();
        }
    }
}
