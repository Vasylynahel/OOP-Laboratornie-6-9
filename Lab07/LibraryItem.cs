namespace Lab07;

// LSP: базовий абстрактний клас для різних типів бібліотечних матеріалів
public abstract class LibraryItem
{
    public string ID { get; set; }
    public string Title { get; set; }
    public abstract int GetLoanPeriod();
}

// Фізична книга — термін видачі 14 днів
public class PhysicalBook : LibraryItem
{
    public override int GetLoanPeriod()
    {
        return 14;
    }
}

// Електронна книга — термін видачі 7 днів
public class DigitalBook : LibraryItem
{
    public override int GetLoanPeriod()
    {
        return 7;
    }
}
