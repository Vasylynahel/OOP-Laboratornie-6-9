namespace Lab08.Models
{
    public class OrderItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Обчислювана вартість позиції
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal Subtotal => Price * Quantity;

        public OrderItem() { }

        public OrderItem(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
}
