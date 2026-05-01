using System;
using System.Collections.Generic;
using Lab07.Models;

namespace Lab07.UI
{
    // Допоміжний клас для форматування виводу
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

        public static void PrintBooksTable(List<Book> books)
        {
            if (books == null || books.Count == 0)
            {
                PrintInfo("Список порожній");
                return;
            }

            // Ширина стовпців на основі найдовшого значення
            int isbnWidth = Math.Max(13, MaxLen(books, b => b.ISBN ?? ""));
            int titleWidth = Math.Max(20, Math.Min(40, MaxLen(books, b => b.Title ?? "")));
            int authorWidth = Math.Max(15, Math.Min(25, MaxLen(books, b => b.Author ?? "")));
            int genreWidth = Math.Max(10, Math.Min(15, MaxLen(books, b => b.Genre ?? "")));

            Console.ForegroundColor = ConsoleColor.Cyan;
            string topBorder = "+" + new string('-', isbnWidth + 2) +
                              "+" + new string('-', titleWidth + 2) +
                              "+" + new string('-', authorWidth + 2) +
                              "+" + new string('-', 6) +
                              "+" + new string('-', genreWidth + 2) + "+";
            Console.WriteLine(topBorder);

            Console.WriteLine($"| {Pad("ISBN", isbnWidth)} | {Pad("Назва", titleWidth)} | " +
                              $"{Pad("Автор", authorWidth)} | {Pad("Рік", 4)} | {Pad("Жанр", genreWidth)} |");
            Console.WriteLine(topBorder);
            Console.ResetColor();

            foreach (var book in books)
            {
                Console.WriteLine($"| {Pad(Cut(book.ISBN, isbnWidth), isbnWidth)} | " +
                                  $"{Pad(Cut(book.Title, titleWidth), titleWidth)} | " +
                                  $"{Pad(Cut(book.Author, authorWidth), authorWidth)} | " +
                                  $"{Pad(book.PublicationYear.ToString(), 4)} | " +
                                  $"{Pad(Cut(book.Genre, genreWidth), genreWidth)} |");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(topBorder);
            Console.ResetColor();

            Console.WriteLine($"\nВсього: {books.Count} книг(а)");
        }

        private static string Pad(string s, int width)
        {
            s ??= "";
            if (s.Length >= width) return s;
            return s + new string(' ', width - s.Length);
        }

        private static string Cut(string s, int maxLen)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Length <= maxLen) return s;
            return s.Substring(0, maxLen - 3) + "...";
        }

        private static int MaxLen<T>(List<T> items, Func<T, string> selector)
        {
            int max = 0;
            foreach (var item in items)
            {
                int len = (selector(item) ?? "").Length;
                if (len > max) max = len;
            }
            return max;
        }
    }
}
