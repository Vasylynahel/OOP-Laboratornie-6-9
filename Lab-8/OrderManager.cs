using System.Collections.Generic;
using System.Linq;
using Lab08.Factory;
using Lab08.Logging;
using Lab08.Models;
using Lab08.Storage;

namespace Lab08.Services
{
    // Менеджер замовлень з Dependency Injection
    public class OrderManager
    {
        private readonly List<Order> _orders;
        private readonly OrderFactory _factory;
        private readonly ILogger _logger;
        private readonly IOrderStorage _storage;

        public OrderManager(OrderFactory factory, ILogger logger, IOrderStorage storage = null)
        {
            _factory = factory;
            _logger = logger;
            _storage = storage;

            if (_storage != null)
            {
                _orders = _storage.Load();
                _logger.LogInformation($"Завантажено {_orders.Count} замовлень зі сховища");
            }
            else
            {
                _orders = new List<Order>();
            }
        }

        public Order CreateOrder(OrderFactory.OrderType type)
        {
            var order = _factory.CreateOrder(type);
            _orders.Add(order);
            _logger.LogInformation($"Створено замовлення типу '{order.GetOrderType()}' з ID: {order.OrderId}");
            SaveChanges();
            return order;
        }

        public void AddItemToOrder(Order order, string name, decimal price, int quantity)
        {
            var item = new OrderItem(name, price, quantity);
            order.Items.Add(item);

            order.CalculateTotal();

            _logger.LogInformation(
                $"До замовлення {order.OrderId} додано: '{name}' x{quantity} по {price:F2} грн");
            SaveChanges();
        }

        public bool RemoveOrder(string orderId)
        {
            var order = GetOrderById(orderId);
            if (order == null)
            {
                _logger.LogError($"Спроба видалити неіснуюче замовлення: {orderId}");
                return false;
            }

            _orders.Remove(order);
            _logger.LogInformation($"Видалено замовлення {orderId}");
            SaveChanges();
            return true;
        }

        public Order GetOrderById(string orderId)
        {
            return _orders.FirstOrDefault(o => o.OrderId == orderId);
        }

        public List<Order> GetAllOrders()
        {
            return _orders.ToList();
        }

        public decimal CalculateTotalRevenue()
        {
            return _orders.Sum(o => o.TotalAmount);
        }

        public Dictionary<string, int> GetOrderCountByType()
        {
            return _orders
                .GroupBy(o => o.GetOrderType())
                .ToDictionary(g => g.Key, g => g.Count());
        }

        private void SaveChanges()
        {
            if (_storage == null) return;

            try
            {
                _storage.Save(_orders);
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"Помилка збереження: {ex.Message}");
            }
        }
    }
}
