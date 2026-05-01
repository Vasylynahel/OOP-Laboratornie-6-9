namespace Lab07.Models
{
    // Модель даних книги
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublicationYear { get; set; }
        public string Genre { get; set; }

        public Book() { }

        public Book(string isbn, string title, string author, int year, string genre = "Невідомий")
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            PublicationYear = year;
            Genre = genre;
        }
    }
}
