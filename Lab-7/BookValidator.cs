using System;
using Lab07.Models;

namespace Lab07.Validation
{
    // Валідатор даних книги (SRP)
    public class BookValidator
    {
        public bool ValidateBook(Book book, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (book == null)
            {
                errorMessage = "Книга не може бути null";
                return false;
            }

            if (string.IsNullOrWhiteSpace(book.ISBN))
            {
                errorMessage = "ISBN не може бути порожнім";
                return false;
            }
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                errorMessage = "Назва книги не може бути порожньою";
                return false;
            }

            // Рік: від 1000 до поточного
            if (book.PublicationYear < 1000 || book.PublicationYear > DateTime.Now.Year)
            {
                errorMessage = $"Рік видання має бути в діапазоні [1000; {DateTime.Now.Year}]";
                return false;
            }

            return true;
        }

        public bool ValidateBook(Book book)
        {
            return ValidateBook(book, out _);
        }
    }
}
