namespace CinemaRental;

/// <summary>
/// Клиент абстрактной фабрики: заказ киноленты.
/// Работает только с интерфейсами ILocalizationFactory / IAudioTrack / ISubtitles
/// и ничего не знает о конкретных русских/английских/немецких классах.
/// </summary>
public sealed class FilmOrder
{
    private ILocalizationFactory _factory;

    public Movie Movie { get; }
    public IAudioTrack AudioTrack { get; private set; }
    public ISubtitles Subtitles { get; private set; }

    public FilmOrder(Movie movie, Language language)
    {
        Movie = movie;
        _factory = LocalizationFactoryProvider.Get(language);
        AudioTrack = _factory.CreateAudioTrack(Movie);
        Subtitles = _factory.CreateSubtitles(Movie);
    }

    /// <summary>Смена языка звуковой дорожки: вместе с ней меняется и язык субтитров.</summary>
    public void ChangeAudioLanguage(Language language) => SwitchFamily(language);

    /// <summary>Смена языка субтитров: вместе с ними меняется и язык звуковой дорожки.</summary>
    public void ChangeSubtitlesLanguage(Language language) => SwitchFamily(language);

    private void SwitchFamily(Language language)
    {
        _factory = LocalizationFactoryProvider.Get(language);
        AudioTrack = _factory.CreateAudioTrack(Movie);
        Subtitles = _factory.CreateSubtitles(Movie);
    }

    public override string ToString() =>
        $"«{Movie.Title}» ({Movie.Year}) | звук: {AudioTrack.FileName} [{AudioTrack.Language}] " +
        $"| субтитры: {Subtitles.FileName} [{Subtitles.Language}]";
}
