namespace CinemaRental;

public enum Language
{
    Russian,
    English,
    German
}

public static class LanguageExtensions
{
    public static string Code(this Language language) => language switch
    {
        Language.Russian => "ru",
        Language.English => "en",
        Language.German => "de",
        _ => throw new ArgumentOutOfRangeException(nameof(language))
    };
}
