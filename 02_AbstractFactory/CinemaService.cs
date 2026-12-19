namespace CinemaRental;

/// <summary>Сервис проката: принимает заказ пользователя.</summary>
public sealed class CinemaService
{
    public FilmOrder Order(string title, Language language)
    {
        Movie movie = MovieCatalog.Find(title)
            ?? throw new ArgumentException($"Кинолента «{title}» отсутствует в каталоге.", nameof(title));
        return new FilmOrder(movie, language);
    }
}
