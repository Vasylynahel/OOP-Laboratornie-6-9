using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab07;

class Program
{
    private static BookRepository _bookRepo;
    private static BookValidator _validator;
    private static LibraryService _libraryService;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        InitializeServices();

        bool continueRunning = true;
        while (continueRunning)
        {
            ShowMenu();
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNewBook();
                    break;
                case "2":
                    SearchBooks();
                    break;
                case "3":
                    ShowAllBooks();
                    break;
                case "4":
                    SendNotification();
                    break;
                case "5":
                    continueRunning = false;
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }

            if (continueRunning)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    private static void InitializeServices()
    {
        // Високий рівень: збереження у JSON-файл
        var storage = new JsonFileBookStorage("library.json");
        _bookRepo = new BookRepository(storage);
        _validator = new BookValidator();
        var notificationService = new EmailNotificationService();
        _libraryService = new LibraryService(notificationService, _bookRepo);

        // Додаємо тестову книгу, якщо бібліотека порожня
        if (!_bookRepo.GetAllBooks().Any())
        {
            _bookRepo.AddBook(new Book
            {
                ISBN = "978-0-7475-3269-9",
                Title = "Гаррі Поттер і філософський камінь",
                Author = "Дж.К. Ролінг",
                PublicationYear = 1997
            });
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("=== Система управління бібліотекою ===");
        Console.WriteLine("1. Додати нову книгу");
        Console.WriteLine("2. Пошук книг");
        Console.WriteLine("3. Показати всі книги");
        Console.WriteLine("4. Надіслати сповіщення");
        Console.WriteLine("5. Вийти");
        Console.Write("\nВиберіть опцію (1-5): ");
    }

    private static void AddNewBook()
    {
        Console.WriteLine("\n=== Додавання нової книги ===");

        Console.Write("Введіть ISBN: ");
        string isbn = Console.ReadLine();

        Console.Write("Введіть назву: ");
        string title = Console.ReadLine();

        Console.Write("Введіть автора: ");
        string author = Console.ReadLine();

        Console.Write("Введіть рік видання: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Помилка: Некоректний рік видання");
            return;
        }

        var book = new Book
        {
            ISBN = isbn,
            Title = title,
            Author = author,
            PublicationYear = year
        };

        if (_validator.ValidateBook(book))
        {
            _bookRepo.AddBook(book);
            Console.WriteLine("Книгу успішно додано!");
        }
        else
        {
            Console.WriteLine("Помилка: Книга не пройшла валідацію");
        }
    }

    private static void SearchBooks()
    {
        Console.WriteLine("\n=== Пошук книг ===");
        Console.WriteLine("1. Пошук за назвою");
        Console.WriteLine("2. Пошук за автором");
        Console.WriteLine("3. Пошук за ISBN");
        Console.WriteLine("4. Пошук за роком видання");
        Console.Write("Виберіть тип пошуку (1-4): ");

        var searchChoice = Console.ReadLine();
        Console.Write("Введіть пошуковий запит: ");
        var searchTerm = Console.ReadLine();

        IBookSearchStrategy searchStrategy;
        switch (searchChoice)
        {
            case "1":
                searchStrategy = new TitleSearchStrategy();
                break;
            case "2":
                searchStrategy = new AuthorSearchStrategy();
                break;
            case "3":
                searchStrategy = new ISBNSearchStrategy();
                break;
            case "4":
                searchStrategy = new YearSearchStrategy();
                break;
            default:
                Console.WriteLine("Невірний вибір типу пошуку");
                return;
        }

        var searcher = new BookSearcher(searchStrategy);
        var foundBooks = searcher.Search(_bookRepo.GetAllBooks(), searchTerm);

        if (foundBooks.Any())
        {
            Console.WriteLine($"\nЗнайдено книг: {foundBooks.Count}");
            foreach (var book in foundBooks)
            {
                Console.WriteLine($"- {book.Title} від {book.Author} ({book.PublicationYear})");
            }
        }
        else
        {
            Console.WriteLine("Книг не знайдено");
        }
    }

    private static void ShowAllBooks()
    {
        Console.WriteLine("\n=== Всі книги в бібліотеці ===");
        var books = _bookRepo.GetAllBooks();

        if (books.Any())
        {
            foreach (var book in books)
            {
                Console.WriteLine($"ISBN: {book.ISBN}");
                Console.WriteLine($"Назва: {book.Title}");
                Console.WriteLine($"Автор: {book.Author}");
                Console.WriteLine($"Рік: {book.PublicationYear}");
                Console.WriteLine(new string('-', 30));
            }
        }
        else
        {
            Console.WriteLine("Бібліотека порожня");
        }
    }

    private static void SendNotification()
    {
        Console.WriteLine("\n=== Надсилання сповіщення ===");
        Console.Write("Введіть email читача: ");
        var email = Console.ReadLine();

        Console.Write("Введіть ISBN книги: ");
        var isbn = Console.ReadLine();

        _libraryService.NotifyAboutOverdue(email, isbn);
    }
}
