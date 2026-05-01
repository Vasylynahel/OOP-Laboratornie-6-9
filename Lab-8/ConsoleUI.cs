using System;
using System.Collections.Generic;
using Lab08.Models;

namespace Lab08.UI
{
    // Форматування консольного виводу
    public static class ConsoleUI
    {
        public static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            string line = new string('═', title.Length + 4);
            Console.WriteLine($"╔{line}╗");
            Console.WriteLine($"║  {title}  ║");
            Console.WriteLine($"╚{line}╝");
            Console.ResetColor();
        }

        public static void PrintSubHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"\n--- {title} ---");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ПОМИЛКА] {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[i] {message}");
            Console.ResetColor();
        }

        public static void PrintMenuItem(string number, string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  [{number}] ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static string Prompt(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"> {prompt}: ");
            Console.ResetColor();
            return Console.ReadLine();
        }

        public static void WaitForKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public static void PrintOrderDetails(Order order)
        {
            if (order == null) return;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n┌─ Замовлення #{order.OrderId} ─────────────────");
            Console.ResetColor();

            Console.WriteLine($"│ Тип:         {order.GetOrderType()}");
            Console.WriteLine($"│ Дата:        {order.OrderDate:dd.MM.yyyy HH:mm:ss}");
            Console.WriteLine($"│ Особливості: {order.GetCalculationDetails()}");

            if (order.Items.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("│ (немає товарів)");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("│ Товари:");
                int idx = 1;
                foreach (var item in order.Items)
                {
                    Console.WriteLine($"│   {idx}. {item.Name} - " +
                                      $"{item.Quantity} x {item.Price:F2} = {item.Subtotal:F2} грн");
                    idx++;
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"│ ЗАГАЛОМ:     {order.TotalAmount:F2} грн");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"└─────────────────────────────────────────────");
            Console.ResetColor();
        }

        public static void PrintOrdersTable(List<Order> orders)
        {
            if (orders == null || orders.Count == 0)
            {
                PrintInfo("Замовлень немає");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+----------+----------------+---------------------+----------+--------------+");
            Console.WriteLine("| ID       | Тип            | Дата                | Товарів  | Сума         |");
            Console.WriteLine("+----------+----------------+---------------------+----------+--------------+");
            Console.ResetColor();

            foreach (var order in orders)
            {
                Console.WriteLine($"| {Pad(order.OrderId, 8)} | " +
                                  $"{Pad(order.GetOrderType(), 14)} | " +
                                  $"{order.OrderDate:dd.MM.yyyy HH:mm:ss} | " +
                                  $"{Pad(order.Items.Count.ToString(), 8)} | " +
                                  $"{Pad(order.TotalAmount.ToString("F2") + " грн", 12)} |");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+----------+----------------+---------------------+----------+--------------+");
            Console.ResetColor();

            Console.WriteLine($"\nВсього замовлень: {orders.Count}");
        }

        private static string Pad(string s, int width)
        {
            s ??= "";
            if (s.Length >= width) return s.Substring(0, width);
            return s + new string(' ', width - s.Length);
        }
    }
}
