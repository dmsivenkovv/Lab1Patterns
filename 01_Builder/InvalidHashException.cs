namespace ArticleConverter;

/// <summary>Хеш-код, указанный в статье, не совпал с вычисленным по тексту.</summary>
public sealed class InvalidHashException : Exception
{
    public string Expected { get; }
    public string Actual { get; }

    public InvalidHashException(string expected, string actual)
        : base($"Хеш-код статьи некорректен. В файле: {expected}; вычислено по тексту: {actual}.")
    {
        Expected = expected;
        Actual = actual;
    }
}
