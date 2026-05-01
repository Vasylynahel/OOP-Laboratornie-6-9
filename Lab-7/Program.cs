using System;
using System.Collections.Generic;
using Lab07.Models;
using Lab07.Notifications;
using Lab07.Search;
using Lab07.Services;
using Lab07.Storage;
using Lab07.UI;
using Lab07.Validation;

namespace Lab07
{
    class Program
    {
        private static BookRepository _bookRepo;
        private static BookValidator _validator;
        private static LibraryService _libraryService;

        private const string BooksFilePath = "books.json";

        private static readonly List<IBookSearchStrategy> SearchStrategies =
            new List<IBookSearchStrategy>
        {
            new TitleSearchStrategy(),
            new AuthorSearchStrategy(),
            new IsbnSearchStrategy(),
            new YearSearchStrategy(),
            new YearRangeSearchStrategy(),
            new GenreSearchStrategy(),
            new UniversalSearchStrategy()
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            try
            {
                InitializeServices();
                RunMainLoop();
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError($"Критична помилка: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void InitializeServices()
        {
            IBookStorage storage = new JsonFileBookStorage(BooksFilePath);
            _bookRepo = new BookRepository(storage);

            _validator = new BookValidator();

            INotificationService notificationService = new EmailNotificationService();
            _libraryService = new LibraryService(notificationService, _bookRepo);

            // Якщо перший запуск - додаємо тестову книгу
            if (_bookRepo.GetAllBooks().Count == 0)
            {
                _bookRepo.AddBook(new Book
                {
                    ISBN = "978-0-7475-3269-9",
                    Title = "Гаррі Поттер і філософський камінь",
                    Author = "Дж.К. Ролінґ",
                    PublicationYear = 1997,
                    Genre = "Фентезі"
                });
                ConsoleUI.PrintInfo("Додано тестову книгу (першого запуску)");
            }
            else
            {
                ConsoleUI.PrintInfo($"Завантажено {_bookRepo.GetAllBooks().Count} книг(а) з файлу");
            }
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
                    case "1": AddNewBook(); break;
                    case "2": SearchBooks(); break;
                    case "3": ShowAllBooks(); break;
                    case "4": SendNotification(); break;
                    case "5": RemoveBook(); break;
                    case "6": ShowStatistics(); break;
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
            ConsoleUI.PrintHeader("Система управління бібліотекою");
            Console.WriteLine();
            ConsoleUI.PrintMenuItem("1", "Додати нову книгу");
            ConsoleUI.PrintMenuItem("2", "Пошук книг (розширений)");
            ConsoleUI.PrintMenuItem("3", "Показати всі книги");
            ConsoleUI.PrintMenuItem("4", "Надіслати сповіщення");
            ConsoleUI.PrintMenuItem("5", "Видалити книгу");
            ConsoleUI.PrintMenuItem("6", "Статистика");
            ConsoleUI.PrintMenuItem("0", "Вийти");
            Console.Write("\n> Виберіть опцію: ");
        }

        private static void AddNewBook()
        {
            ConsoleUI.PrintSubHeader("Додавання нової книги");

            string isbn = ConsoleUI.Prompt("Введіть ISBN");
            string title = ConsoleUI.Prompt("Введіть назву");
            string author = ConsoleUI.Prompt("Введіть автора");

            string yearStr = ConsoleUI.Prompt("Введіть рік видання");
            if (!int.TryParse(yearStr, out int year))
            {
                ConsoleUI.PrintError("Некоректний рік видання");
                return;
            }

            string genre = ConsoleUI.Prompt("Введіть жанр (необов'язково)");
            if (string.IsNullOrWhiteSpace(genre)) genre = "Невідомий";

            var book = new Book
            {
                ISBN = isbn,
                Title = title,
                Author = author,
                PublicationYear = year,
                Genre = genre
            };

            if (_bookRepo.GetBookByISBN(isbn) != null)
            {
                ConsoleUI.PrintError($"Книга з ISBN '{isbn}' вже існує в базі");
                return;
            }

            if (_validator.ValidateBook(book, out string error))
            {
                _bookRepo.AddBook(book);
                ConsoleUI.PrintSuccess($"Книгу '{title}' успішно додано до бібліотеки!");
            }
            else
            {
                ConsoleUI.PrintError($"Книга не пройшла валідацію: {error}");
            }
        }

        private static void SearchBooks()
        {
            ConsoleUI.PrintSubHeader("Розширений пошук книг");

            Console.WriteLine("Доступні типи пошуку:");
            for (int i = 0; i < SearchStrategies.Count; i++)
            {
                ConsoleUI.PrintMenuItem((i + 1).ToString(), SearchStrategies[i].Name);
            }
            Console.WriteLine();

            string choiceStr = ConsoleUI.Prompt($"Виберіть тип пошуку (1-{SearchStrategies.Count})");
            if (!int.TryParse(choiceStr, out int choice) ||
                choice < 1 || choice > SearchStrategies.Count)
            {
                ConsoleUI.PrintError("Невірний вибір типу пошуку");
                return;
            }

            IBookSearchStrategy strategy = SearchStrategies[choice - 1];
            string searchTerm = ConsoleUI.Prompt($"Введіть пошуковий запит для пошуку '{strategy.Name}'");

            var searcher = new BookSearcher(strategy);
            var foundBooks = searcher.Search(_bookRepo.GetAllBooks(), searchTerm);

            if (foundBooks.Count > 0)
            {
                ConsoleUI.PrintSuccess($"Знайдено книг: {foundBooks.Count}");
                ConsoleUI.PrintBooksTable(foundBooks);
            }
            else
            {
                ConsoleUI.PrintInfo("За вашим запитом нічого не знайдено");
            }
        }

        private static void ShowAllBooks()
        {
            ConsoleUI.PrintSubHeader("Всі книги в бібліотеці");
            var books = _bookRepo.GetAllBooks();
            ConsoleUI.PrintBooksTable(books);
        }

        private static void SendNotification()
        {
            ConsoleUI.PrintSubHeader("Надсилання сповіщення");

            string email = ConsoleUI.Prompt("Введіть email читача");
            if (string.IsNullOrWhiteSpace(email))
            {
                ConsoleUI.PrintError("Email не може бути порожнім");
                return;
            }

            string isbn = ConsoleUI.Prompt("Введіть ISBN книги");
            _libraryService.NotifyAboutOverdue(email, isbn);
        }

        private static void RemoveBook()
        {
            ConsoleUI.PrintSubHeader("Видалення книги");

            string isbn = ConsoleUI.Prompt("Введіть ISBN книги для видалення");
            var book = _bookRepo.GetBookByISBN(isbn);
            if (book == null)
            {
                ConsoleUI.PrintError($"Книгу з ISBN '{isbn}' не знайдено");
                return;
            }

            Console.WriteLine($"Знайдено: '{book.Title}' від {book.Author}");
            string confirm = ConsoleUI.Prompt("Підтвердити видалення? (так/ні)");
            if (confirm?.Trim().ToLower() == "так" || confirm?.Trim().ToLower() == "y")
            {
                if (_bookRepo.RemoveBook(isbn))
                    ConsoleUI.PrintSuccess("Книгу видалено");
                else
                    ConsoleUI.PrintError("Не вдалося видалити книгу");
            }
            else
            {
                ConsoleUI.PrintInfo("Операцію скасовано");
            }
        }

        private static void ShowStatistics()
        {
            ConsoleUI.PrintSubHeader("Статистика бібліотеки");
            var books = _bookRepo.GetAllBooks();

            if (books.Count == 0)
            {
                ConsoleUI.PrintInfo("Бібліотека порожня");
                return;
            }

            int totalBooks = books.Count;
            var uniqueAuthors = new HashSet<string>();
            var uniqueGenres = new HashSet<string>();
            int oldestYear = int.MaxValue;
            int newestYear = int.MinValue;

            foreach (var b in books)
            {
                if (!string.IsNullOrEmpty(b.Author)) uniqueAuthors.Add(b.Author);
                if (!string.IsNullOrEmpty(b.Genre)) uniqueGenres.Add(b.Genre);
                if (b.PublicationYear < oldestYear) oldestYear = b.PublicationYear;
                if (b.PublicationYear > newestYear) newestYear = b.PublicationYear;
            }

            Console.WriteLine($"Всього книг:        {totalBooks}");
            Console.WriteLine($"Унікальних авторів: {uniqueAuthors.Count}");
            Console.WriteLine($"Унікальних жанрів:  {uniqueGenres.Count}");
            Console.WriteLine($"Найстаріша книга:   {oldestYear} рік");
            Console.WriteLine($"Найновіша книга:    {newestYear} рік");
        }
    }
}
