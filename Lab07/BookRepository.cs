namespace Lab07;

// SRP: клас відповідає лише за зберігання та управління колекцією книг
public class BookRepository
{
    private List<Book> books;
    private readonly IBookStorage _storage;

    public BookRepository(IBookStorage storage)
    {
        _storage = storage;
        books = _storage.Load();
    }

    public void AddBook(Book book)
    {
        books.Add(book);
        _storage.Save(books);
    }

    public Book GetBookByISBN(string isbn)
    {
        return books.FirstOrDefault(b => b.ISBN == isbn);
    }

    public List<Book> GetAllBooks()
    {
        return books.ToList();
    }
}
