namespace CinemaRental;

/// <summary>
/// Абстрактная фабрика: создаёт СЕМЕЙСТВО связанных продуктов —
/// звуковую дорожку и субтитры одного и того же языка.
/// Так гарантируется, что язык дорожки и язык субтитров всегда совпадают.
/// </summary>
public interface ILocalizationFactory
{
    Language Language { get; }
    IAudioTrack CreateAudioTrack(Movie movie);
    ISubtitles CreateSubtitles(Movie movie);
}

public sealed class RussianLocalizationFactory : ILocalizationFactory
{
    public Language Language => Language.Russian;
    public IAudioTrack CreateAudioTrack(Movie movie) => new RussianAudioTrack(movie);
    public ISubtitles CreateSubtitles(Movie movie) => new RussianSubtitles(movie);
}

public sealed class EnglishLocalizationFactory : ILocalizationFactory
{
    public Language Language => Language.English;
    public IAudioTrack CreateAudioTrack(Movie movie) => new EnglishAudioTrack(movie);
    public ISubtitles CreateSubtitles(Movie movie) => new EnglishSubtitles(movie);
}

public sealed class GermanLocalizationFactory : ILocalizationFactory
{
    public Language Language => Language.German;
    public IAudioTrack CreateAudioTrack(Movie movie) => new GermanAudioTrack(movie);
    public ISubtitles CreateSubtitles(Movie movie) => new GermanSubtitles(movie);
}

/// <summary>Выбор конкретной фабрики по языку (единственное место, где «знают» конкретные фабрики).</summary>
public static class LocalizationFactoryProvider
{
    private static readonly Dictionary<Language, ILocalizationFactory> Factories = new()
    {
        [Language.Russian] = new RussianLocalizationFactory(),
        [Language.English] = new EnglishLocalizationFactory(),
        [Language.German] = new GermanLocalizationFactory(),
    };

    public static ILocalizationFactory Get(Language language) => Factories[language];
}
