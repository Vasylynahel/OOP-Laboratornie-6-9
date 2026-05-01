namespace Lab07;

// DIP: інтерфейс для збереження/завантаження книг
public interface IBookStorage
{
    List<Book> Load();
    void Save(List<Book> books);
}
