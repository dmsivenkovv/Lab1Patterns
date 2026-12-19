using System.Text;

namespace FigureSpawner;

/// <summary>
/// Абстрактный продукт Factory Method и одновременно Prototype.
/// Содержит набор клеток; копия получается глубоким копированием списка клеток.
/// </summary>
public abstract class Figure : IPrototype<Figure>
{
    public string Name { get; }
    public List<Cell> Cells { get; }
    public abstract bool IsSuper { get; }
    protected abstract char Symbol { get; }

    /// <summary>Создание фигуры по шаблону: '#' — клетка, любой другой символ — пустое место.</summary>
    protected Figure(string name, params string[] shape)
    {
        Name = name;
        Cells = new List<Cell>();
        for (int y = 0; y < shape.Length; y++)
            for (int x = 0; x < shape[y].Length; x++)
                if (shape[y][x] == '#')
                    Cells.Add(new Cell(x, y));
    }

    /// <summary>Конструктор копирования, используется в Clone().</summary>
    protected Figure(Figure source)
    {
        Name = source.Name;
        Cells = new List<Cell>(source.Cells); // Cell — struct, поэтому копия глубокая
    }

    public abstract Figure Clone();

    /// <summary>Сдвиг фигуры (демонстрация того, что копия независима от оригинала).</summary>
    public void Move(int dx, int dy)
    {
        for (int i = 0; i < Cells.Count; i++)
            Cells[i] = new Cell(Cells[i].X + dx, Cells[i].Y + dy);
    }

    public string Render()
    {
        int minX = Cells.Min(c => c.X), minY = Cells.Min(c => c.Y);
        int maxX = Cells.Max(c => c.X), maxY = Cells.Max(c => c.Y);
        var sb = new StringBuilder();
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                bool filled = Cells.Contains(new Cell(x, y));
                sb.Append(filled ? new string(Symbol, 2) : "  ");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public override string ToString() =>
        $"{Name} ({(IsSuper ? "суперфигура" : "обычная")}, клеток: {Cells.Count})";
}

/// <summary>Обычная фигура (4 клетки).</summary>
public sealed class RegularFigure : Figure
{
    public override bool IsSuper => false;
    protected override char Symbol => '█';

    public RegularFigure(string name, params string[] shape) : base(name, shape) { }
    private RegularFigure(RegularFigure source) : base(source) { }

    public override Figure Clone() => new RegularFigure(this);
}

/// <summary>Суперфигура: больше клеток, чем у обычной.</summary>
public sealed class SuperFigure : Figure
{
    public override bool IsSuper => true;
    protected override char Symbol => '▒';

    public SuperFigure(string name, params string[] shape) : base(name, shape) { }
    private SuperFigure(SuperFigure source) : base(source) { }

    public override Figure Clone() => new SuperFigure(this);
}
