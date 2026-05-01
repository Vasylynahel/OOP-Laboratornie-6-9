using System;

namespace Lab07.Notifications
{
    // Інтерфейс сповіщень (DIP)
    public interface INotificationService
    {
        void SendNotification(string message, string recipient);
    }

    // Email-сповіщення (імітація)
    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string message, string recipient)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[EMAIL] Відправлено email для {recipient}");
            Console.WriteLine($"        Повідомлення: {message}");
            Console.ResetColor();
        }
    }

    // SMS-сповіщення
    public class SmsNotificationService : INotificationService
    {
        public void SendNotification(string message, string recipient)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"[SMS] -> {recipient}: {message}");
            Console.ResetColor();
        }
    }

    // Консольні сповіщення
    public class ConsoleNotificationService : INotificationService
    {
        public void SendNotification(string message, string recipient)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[CONSOLE] Для '{recipient}': {message}");
            Console.ResetColor();
        }
    }
}
