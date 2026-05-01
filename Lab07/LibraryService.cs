namespace Lab07;

// DIP: сервіс бібліотеки залежить від абстракцій
public class LibraryService
{
    private readonly INotificationService _notificationService;
    private readonly BookRepository _bookRepository;

    public LibraryService(INotificationService notificationService,
                          BookRepository bookRepository)
    {
        _notificationService = notificationService;
        _bookRepository = bookRepository;
    }

    public void NotifyAboutOverdue(string memberId, string bookId)
    {
        var book = _bookRepository.GetBookByISBN(bookId);
        _notificationService.SendNotification(
            $"Книга '{book.Title}' прострочена.",
            memberId);
    }
}
