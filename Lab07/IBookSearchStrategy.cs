namespace Lab07;

// OCP: інтерфейс для стратегій пошуку книг
public interface IBookSearchStrategy
{
    List<Book> Search(List<Book> books, string searchTerm);
}

// Пошук за назвою
public class TitleSearchStrategy : IBookSearchStrategy
{
    public List<Book> Search(List<Book> books, string searchTerm)
    {
        return books.Where(b =>
            b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}

// Пошук за автором
public class AuthorSearchStrategy : IBookSearchStrategy
{
    public List<Book> Search(List<Book> books, string searchTerm)
    {
        return books.Where(b =>
            b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}

// Достатній рівень: пошук за ISBN
public class ISBNSearchStrategy : IBookSearchStrategy
{
    public List<Book> Search(List<Book> books, string searchTerm)
    {
        return books.Where(b =>
            b.ISBN.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}

// Достатній рівень: пошук за роком видання
public class YearSearchStrategy : IBookSearchStrategy
{
    public List<Book> Search(List<Book> books, string searchTerm)
    {
        if (int.TryParse(searchTerm, out int year))
            return books.Where(b => b.PublicationYear == year).ToList();
        return new List<Book>();
    }
}
