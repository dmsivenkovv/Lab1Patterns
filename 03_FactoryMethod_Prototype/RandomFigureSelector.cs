namespace FigureSpawner;

/// <summary>
/// Случайный выбор фигуры: с вероятностью superChance выбирается создатель суперфигур,
/// иначе — создатель обычных. Клиент работает только с абстракцией FigureCreator/Figure.
/// </summary>
public sealed class RandomFigureSelector
{
    private readonly Random _rng;
    private readonly double _superChance;
    private readonly FigureCreator _regular;
    private readonly FigureCreator _super;

    public RandomFigureSelector(Random rng, double superChance = 0.2)
    {
        if (superChance is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(superChance), "Вероятность должна быть в диапазоне [0; 1].");

        _rng = rng;
        _superChance = superChance;
        _regular = new RegularFigureCreator(rng);
        _super = new SuperFigureCreator(rng);
    }

    public Figure Next()
    {
        FigureCreator creator = _rng.NextDouble() < _superChance ? _super : _regular;
        return creator.Spawn();
    }
}
