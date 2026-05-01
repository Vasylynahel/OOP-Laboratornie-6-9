using System;
using System.Collections.Generic;
using System.Linq;
using Lab07.Models;

namespace Lab07.Search
{
    // Інтерфейс стратегії пошуку (Strategy, OCP)
    public interface IBookSearchStrategy
    {
        List<Book> Search(List<Book> books, string searchTerm);
        string Name { get; }
    }

    public class TitleSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За назвою";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            return books.Where(b =>
                !string.IsNullOrEmpty(b.Title) &&
                b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public class AuthorSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За автором";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            return books.Where(b =>
                !string.IsNullOrEmpty(b.Author) &&
                b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public class IsbnSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За ISBN";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            return books.Where(b => b.ISBN == searchTerm.Trim()).ToList();
        }
    }

    public class YearSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За роком видання";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (!int.TryParse(searchTerm, out int year))
                return new List<Book>();
            return books.Where(b => b.PublicationYear == year).ToList();
        }
    }

    // Формат вводу: '1990-2000'
    public class YearRangeSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За діапазоном років (1990-2000)";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            var parts = searchTerm.Split('-');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0].Trim(), out int from) ||
                !int.TryParse(parts[1].Trim(), out int to))
                return new List<Book>();

            return books.Where(b =>
                b.PublicationYear >= from && b.PublicationYear <= to).ToList();
        }
    }

    public class GenreSearchStrategy : IBookSearchStrategy
    {
        public string Name => "За жанром";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            return books.Where(b =>
                !string.IsNullOrEmpty(b.Genre) &&
                b.Genre.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public class UniversalSearchStrategy : IBookSearchStrategy
    {
        public string Name => "Універсальний (всі поля)";

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return new List<Book>();
            return books.Where(b =>
                (b.Title?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (b.Author?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (b.Genre?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }
    }

    // Контекст пошуку - делегує стратегії
    public class BookSearcher
    {
        private readonly IBookSearchStrategy _searchStrategy;

        public BookSearcher(IBookSearchStrategy searchStrategy)
        {
            _searchStrategy = searchStrategy;
        }

        public List<Book> Search(List<Book> books, string searchTerm)
        {
            return _searchStrategy.Search(books, searchTerm);
        }
    }
}
