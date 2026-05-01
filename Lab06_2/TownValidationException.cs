namespace Lab06_2;

public class TownValidationException : Exception
{
    public TownValidationException(string message)
        : base(message)
    {
    }

    public TownValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
