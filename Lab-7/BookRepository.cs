using System.Collections.Generic;
using System.Linq;
using Lab07.Models;

namespace Lab07.Storage
{
    // Репозиторій книг з підтримкою зовнішнього сховища (DIP)
    public class BookRepository
    {
        private List<Book> _books;
        private readonly IBookStorage _storage;

        public BookRepository()
        {
            _books = new List<Book>();
            _storage = null;
        }

        public BookRepository(IBookStorage storage)
        {
            _storage = storage;
            _books = _storage.Load();
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
            SaveChanges();
        }

        public Book GetBookByISBN(string isbn)
        {
            return _books.FirstOrDefault(b => b.ISBN == isbn);
        }

        public List<Book> GetAllBooks()
        {
            return _books.ToList();
        }

        public bool RemoveBook(string isbn)
        {
            var book = GetBookByISBN(isbn);
            if (book == null) return false;
            _books.Remove(book);
            SaveChanges();
            return true;
        }

        private void SaveChanges()
        {
            _storage?.Save(_books);
        }
    }
}
