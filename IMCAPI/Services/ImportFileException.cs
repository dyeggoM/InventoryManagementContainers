namespace IMCAPI.Services;

public sealed class ImportFileException : Exception
{
    public ImportFileException(string message) : base(message)
    {
    }
}
