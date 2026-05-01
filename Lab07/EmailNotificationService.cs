namespace Lab07;

// DIP: конкретна реалізація сервісу сповіщень
public class EmailNotificationService : INotificationService
{
    public void SendNotification(string message, string recipient)
    {
        Console.WriteLine($"Відправлено email для {recipient}: {message}");
    }
}
