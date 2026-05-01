using System;
using System.Collections.Generic;
using Lab08.Factory;
using Lab08.Logging;
using Lab08.Models;
using Lab08.Services;
using Lab08.Storage;
using Lab08.UI;

namespace Lab08
{
    class Program
    {
        private static OrderManager _orderManager;
        private static ILogger _logger;
        private const string OrdersFilePath = "orders.json";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            try
            {
                InitializeSystem();
                RunMainLoop();
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError($"Критична помилка: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void InitializeSystem()
        {
            var factory = new OrderFactory();
            _logger = ConsoleLogger.Instance;
            IOrderStorage storage = new JsonOrderStorage(OrdersFilePath);
            _orderManager = new OrderManager(factory, _logger, storage);
            _logger.LogInformation("Систему ініціалізовано");
        }

        private static void RunMainLoop()
        {
            bool continueRunning = true;
            while (continueRunning)
            {
                ShowMenu();
                var choice = Console.ReadLine();

                Console.WriteLine();
                switch (choice)
                {
                    case "1": CreateNewOrder(); break;
                    case "2": AddItemToOrder(); break;
                    case "3": ShowOrderHistory(); break;
                    case "4": ShowOrderDetails(); break;
                    case "5": ShowTotalRevenue(); break;
                    case "6": ShowStatistics(); break;
                    case "7": ViewLogs(); break;
                    case "8": ClearLogs(); break;
                    case "9": RemoveOrder(); break;
                    case "0": continueRunning = false; break;
                    default:
                        ConsoleUI.PrintError("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                if (continueRunning)
                {
                    ConsoleUI.WaitForKey();
                    Console.Clear();
                }
            }

            ConsoleUI.PrintInfo("До побачення!");
        }

        private static void ShowMenu()
        {
            ConsoleUI.PrintHeader("Система управління замовленнями");
            Console.WriteLine();
            ConsoleUI.PrintMenuItem("1", "Створити нове замовлення");
            ConsoleUI.PrintMenuItem("2", "Додати товар до замовлення");
            ConsoleUI.PrintMenuItem("3", "Показати історію замовлень");
            ConsoleUI.PrintMenuItem("4", "Деталі замовлення");
            ConsoleUI.PrintMenuItem("5", "Загальна сума всіх замовлень");
            ConsoleUI.PrintMenuItem("6", "Статистика по типах");
            ConsoleUI.PrintMenuItem("7", "Переглянути журнал логів");
            ConsoleUI.PrintMenuItem("8", "Очистити журнал логів");
            ConsoleUI.PrintMenuItem("9", "Видалити замовлення");
            ConsoleUI.PrintMenuItem("0", "Вийти");
            Console.Write("\n> Виберіть опцію: ");
        }

        private static void CreateNewOrder()
        {
            ConsoleUI.PrintSubHeader("Створення нового замовлення");

            Console.WriteLine("Доступні типи замовлень:");
            var types = (OrderFactory.OrderType[])Enum.GetValues(typeof(OrderFactory.OrderType));
            for (int i = 0; i < types.Length; i++)
            {
                ConsoleUI.PrintMenuItem((i + 1).ToString(),
                    OrderFactory.GetTypeDisplayName(types[i]));
            }
            Console.WriteLine();

            string choiceStr = ConsoleUI.Prompt($"Виберіть тип (1-{types.Length})");
            if (!int.TryParse(choiceStr, out int idx) || idx < 1 || idx > types.Length)
            {
                ConsoleUI.PrintError("Невірний вибір типу замовлення");
                return;
            }

            var order = _orderManager.CreateOrder(types[idx - 1]);
            ConsoleUI.PrintSuccess($"Створено замовлення з ID: {order.OrderId}");
            ConsoleUI.PrintInfo($"Тип: {order.GetOrderType()}. {order.GetCalculationDetails()}");
        }

        private static void AddItemToOrder()
        {
            ConsoleUI.PrintSubHeader("Додавання товару до замовлення");

            var orders = _orderManager.GetAllOrders();
            if (orders.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає активних замовлень. Спочатку створіть замовлення.");
                return;
            }

            Console.WriteLine("Доступні замовлення:");
            ConsoleUI.PrintOrdersTable(orders);

            string orderId = ConsoleUI.Prompt("Введіть ID замовлення");
            var selectedOrder = _orderManager.GetOrderById(orderId);

            if (selectedOrder == null)
            {
                ConsoleUI.PrintError($"Замовлення з ID '{orderId}' не знайдено");
                return;
            }

            string itemName = ConsoleUI.Prompt("Введіть назву товару");
            if (string.IsNullOrWhiteSpace(itemName))
            {
                ConsoleUI.PrintError("Назва товару не може бути порожньою");
                return;
            }

            string priceStr = ConsoleUI.Prompt("Введіть ціну")?.Replace(',', '.');
            if (!decimal.TryParse(priceStr, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                ConsoleUI.PrintError("Некоректна ціна (має бути додатнім числом)");
                return;
            }

            string qtyStr = ConsoleUI.Prompt("Введіть кількість");
            if (!int.TryParse(qtyStr, out int quantity) || quantity <= 0)
            {
                ConsoleUI.PrintError("Некоректна кількість (має бути додатнім цілим числом)");
                return;
            }

            _orderManager.AddItemToOrder(selectedOrder, itemName, price, quantity);
            ConsoleUI.PrintSuccess($"Товар '{itemName}' додано! Нова сума замовлення: {selectedOrder.TotalAmount:F2} грн");
        }

        private static void ShowOrderHistory()
        {
            ConsoleUI.PrintSubHeader("Історія замовлень");
            ConsoleUI.PrintOrdersTable(_orderManager.GetAllOrders());
        }

        private static void ShowOrderDetails()
        {
            ConsoleUI.PrintSubHeader("Деталі замовлення");

            var orders = _orderManager.GetAllOrders();
            if (orders.Count == 0)
            {
                ConsoleUI.PrintInfo("Замовлень немає");
                return;
            }

            ConsoleUI.PrintOrdersTable(orders);
            string orderId = ConsoleUI.Prompt("Введіть ID замовлення для перегляду");
            var order = _orderManager.GetOrderById(orderId);

            if (order == null)
            {
                ConsoleUI.PrintError($"Замовлення з ID '{orderId}' не знайдено");
                return;
            }

            ConsoleUI.PrintOrderDetails(order);
        }

        private static void ShowTotalRevenue()
        {
            ConsoleUI.PrintSubHeader("Загальна виручка");

            decimal total = _orderManager.CalculateTotalRevenue();
            int count = _orderManager.GetAllOrders().Count;

            Console.WriteLine($"Кількість замовлень: {count}");
            Console.WriteLine($"Загальна сума:       {total:F2} грн");

            if (count > 0)
                Console.WriteLine($"Середній чек:        {total / count:F2} грн");
        }

        private static void ShowStatistics()
        {
            ConsoleUI.PrintSubHeader("Статистика по типах замовлень");

            var stats = _orderManager.GetOrderCountByType();
            if (stats.Count == 0)
            {
                ConsoleUI.PrintInfo("Замовлень немає");
                return;
            }

            foreach (var pair in stats)
            {
                Console.WriteLine($"  {pair.Key,-15} : {pair.Value} замовл.");
            }
        }

        private static void ViewLogs()
        {
            ConsoleUI.PrintSubHeader("Журнал логів");

            var logs = _logger.GetLogs();
            if (logs.Count == 0)
            {
                ConsoleUI.PrintInfo("Журнал порожній");
                return;
            }

            foreach (var log in logs)
            {
                if (log.Contains("[ERROR]"))
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(log);
            }
            Console.ResetColor();

            Console.WriteLine($"\nВсього записів: {logs.Count}");
        }

        private static void ClearLogs()
        {
            _logger.ClearLogs();
            ConsoleUI.PrintSuccess("Журнал логів очищено");
        }

        private static void RemoveOrder()
        {
            ConsoleUI.PrintSubHeader("Видалення замовлення");

            var orders = _orderManager.GetAllOrders();
            if (orders.Count == 0)
            {
                ConsoleUI.PrintInfo("Замовлень немає");
                return;
            }

            ConsoleUI.PrintOrdersTable(orders);
            string orderId = ConsoleUI.Prompt("Введіть ID замовлення для видалення");

            string confirm = ConsoleUI.Prompt("Підтвердити видалення? (так/ні)");
            if (confirm?.Trim().ToLower() != "так" && confirm?.Trim().ToLower() != "y")
            {
                ConsoleUI.PrintInfo("Операцію скасовано");
                return;
            }

            if (_orderManager.RemoveOrder(orderId))
                ConsoleUI.PrintSuccess("Замовлення видалено");
            else
                ConsoleUI.PrintError("Замовлення не знайдено");
        }
    }
}
