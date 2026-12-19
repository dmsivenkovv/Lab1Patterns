namespace CinemaRental;

/// <summary>Кинолента из каталога проката.</summary>
public sealed record Movie(string Title, int Year, string FileName);

public static class MovieCatalog
{
    public static IReadOnlyList<Movie> All { get; } = new[]
    {
        new Movie("Начало", 2010, "inception"),
        new Movie("Матрица", 1999, "matrix"),
        new Movie("Интерстеллар", 2014, "interstellar"),
    };

    public static Movie? Find(string title) =>
        All.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
}
