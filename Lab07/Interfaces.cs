namespace Lab07;

// ISP: розділення інтерфейсів користувача бібліотеки
public interface IBookBorrower
{
    void BorrowBook(string bookId);
    void ReturnBook(string bookId);
}

public interface IBookReserver
{
    void ReserveBook(string bookId);
    void CancelReservation(string bookId);
}

public interface ILibraryMember : IBookBorrower, IBookReserver
{
    string GetMembershipStatus();
}

// DIP: інтерфейс для сервісу сповіщень
public interface INotificationService
{
    void SendNotification(string message, string recipient);
}
