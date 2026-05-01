namespace Lab07;

// OCP: клас делегує пошук обраній стратегії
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
