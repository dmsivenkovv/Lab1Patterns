namespace CinemaRental;

// ---------- Абстрактные продукты ----------

/// <summary>Абстрактный продукт A: звуковая дорожка.</summary>
public interface IAudioTrack
{
    Language Language { get; }
    string FileName { get; }
}

/// <summary>Абстрактный продукт B: файл субтитров.</summary>
public interface ISubtitles
{
    Language Language { get; }
    string FileName { get; }
}

// ---------- Конкретные продукты: русское семейство ----------

public sealed class RussianAudioTrack(Movie movie) : IAudioTrack
{
    public Language Language => Language.Russian;
    public string FileName => $"{movie.FileName}.ru.ac3";
}

public sealed class RussianSubtitles(Movie movie) : ISubtitles
{
    public Language Language => Language.Russian;
    public string FileName => $"{movie.FileName}.ru.srt";
}

// ---------- Конкретные продукты: английское семейство ----------

public sealed class EnglishAudioTrack(Movie movie) : IAudioTrack
{
    public Language Language => Language.English;
    public string FileName => $"{movie.FileName}.en.ac3";
}

public sealed class EnglishSubtitles(Movie movie) : ISubtitles
{
    public Language Language => Language.English;
    public string FileName => $"{movie.FileName}.en.srt";
}

// ---------- Конкретные продукты: немецкое семейство ----------

public sealed class GermanAudioTrack(Movie movie) : IAudioTrack
{
    public Language Language => Language.German;
    public string FileName => $"{movie.FileName}.de.ac3";
}

public sealed class GermanSubtitles(Movie movie) : ISubtitles
{
    public Language Language => Language.German;
    public string FileName => $"{movie.FileName}.de.srt";
}
