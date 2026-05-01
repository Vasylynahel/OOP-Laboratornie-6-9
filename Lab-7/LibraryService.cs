using Lab07.Notifications;
using Lab07.Storage;

namespace Lab07.Services
{
    // Сервіс бібліотеки з DI
    public class LibraryService
    {
        private readonly INotificationService _notificationService;
        private readonly BookRepository _bookRepository;

        public LibraryService(INotificationService notificationService, BookRepository bookRepository)
        {
            _notificationService = notificationService;
            _bookRepository = bookRepository;
        }

        public void NotifyAboutOverdue(string memberId, string bookId)
        {
            var book = _bookRepository.GetBookByISBN(bookId);
            if (book == null)
            {
                _notificationService.SendNotification(
                    $"Помилка: книгу з ISBN {bookId} не знайдено в системі.",
                    memberId);
                return;
            }

            _notificationService.SendNotification(
                $"Книга '{book.Title}' (автор: {book.Author}) прострочена. Поверніть її якнайшвидше!",
                memberId);
        }

        public void NotifyAboutNewBook(string memberId, string bookId)
        {
            var book = _bookRepository.GetBookByISBN(bookId);
            if (book == null) return;

            _notificationService.SendNotification(
                $"У бібліотеку надійшла нова книга: '{book.Title}' від {book.Author}.",
                memberId);
        }
    }
}
