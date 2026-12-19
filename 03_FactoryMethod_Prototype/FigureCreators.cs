namespace FigureSpawner;

/// <summary>
/// Creator (Factory Method). Фабричный метод CreateFigure() реализуют наследники.
/// Метод Spawn() — общая логика, которая работает с абстрактным Figure.
/// </summary>
public abstract class FigureCreator
{
    protected readonly Random Rng;

    protected FigureCreator(Random rng) => Rng = rng;

    /// <summary>Фабричный метод: случайно выбирает фигуру из конечного набора.</summary>
    protected abstract Figure CreateFigure();

    public Figure Spawn() => CreateFigure();
}

/// <summary>
/// Базовый класс для создателей, хранящих реестр прототипов.
/// Фабричный метод не вызывает new, а клонирует случайный прототип.
/// </summary>
public abstract class PrototypeFigureCreator : FigureCreator
{
    private readonly IReadOnlyList<Figure> _prototypes;

    protected PrototypeFigureCreator(Random rng, IReadOnlyList<Figure> prototypes) : base(rng)
        => _prototypes = prototypes;

    protected override Figure CreateFigure() => _prototypes[Rng.Next(_prototypes.Count)].Clone();
}

/// <summary>Конкретный создатель обычных фигур (тетрамино, 4 клетки).</summary>
public sealed class RegularFigureCreator : PrototypeFigureCreator
{
    public RegularFigureCreator(Random rng) : base(rng, new Figure[]
    {
        new RegularFigure("I", "####"),
        new RegularFigure("O", "##", "##"),
        new RegularFigure("T", ".#.", "###"),
        new RegularFigure("L", "#.", "#.", "##"),
        new RegularFigure("J", ".#", ".#", "##"),
        new RegularFigure("S", ".##", "##."),
        new RegularFigure("Z", "##.", ".##"),
    }) { }
}

/// <summary>Конкретный создатель суперфигур (5–9 клеток).</summary>
public sealed class SuperFigureCreator : PrototypeFigureCreator
{
    public SuperFigureCreator(Random rng) : base(rng, new Figure[]
    {
        new SuperFigure("Plus", ".#.", "###", ".#."),
        new SuperFigure("U", "#.#", "###"),
        new SuperFigure("Stairs", "#..", "##.", "###"),
        new SuperFigure("Big square", "###", "###", "###"),
    }) { }
}
