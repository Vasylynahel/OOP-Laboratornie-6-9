namespace Lab07;

// SRP: клас відповідає виключно за валідацію даних книги
public class BookValidator
{
    public bool ValidateBook(Book book)
    {
        if (string.IsNullOrEmpty(book.ISBN) || string.IsNullOrEmpty(book.Title))
            return false;

        if (book.PublicationYear < 1000 || book.PublicationYear > DateTime.Now.Year)
            return false;

        return true;
    }
}
