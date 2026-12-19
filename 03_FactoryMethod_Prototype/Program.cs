using System.Text;
using FigureSpawner;

Console.OutputEncoding = Encoding.UTF8;

var selector = new RandomFigureSelector(new Random(2024), superChance: 0.25);

Console.WriteLine("=== 1. Случайный выбор 10 фигур (шанс суперфигуры 25%) ===");
var generated = new List<Figure>();
for (int i = 1; i <= 10; i++)
{
    Figure f = selector.Next();
    generated.Add(f);
    Console.WriteLine($"{i,2}. {f}");
}
Console.WriteLine($"Суперфигур выпало: {generated.Count(f => f.IsSuper)} из {generated.Count}");

Console.WriteLine();
Console.WriteLine("=== 2. Копирование фигур (Prototype) ===");
Figure original = generated.FirstOrDefault(f => f.IsSuper) ?? generated[0];
Figure copy = original.Clone();

Console.WriteLine($"Оригинал: {original}");
Console.Write(original.Render());
Console.WriteLine($"Копия — тот же объект? {ReferenceEquals(original, copy)}; " +
                  $"тип совпадает? {original.GetType() == copy.GetType()}; " +
                  $"клетки равны? {original.Cells.SequenceEqual(copy.Cells)}");

copy.Move(5, 3);
Console.WriteLine("После сдвига копии на (5; 3) оригинал не изменился:");
Console.WriteLine($"  первая клетка оригинала: {original.Cells[0]}");
Console.WriteLine($"  первая клетка копии:     {copy.Cells[0]}");

Console.WriteLine();
Console.WriteLine("=== 3. Статистика на 10 000 выборов (шанс суперфигуры 20%) ===");
var stat = new RandomFigureSelector(new Random(1), 0.2);
var counts = new Dictionary<string, int>();
for (int i = 0; i < 10_000; i++)
{
    Figure f = stat.Next();
    counts[f.Name] = counts.GetValueOrDefault(f.Name) + 1;
}
foreach (var (name, count) in counts.OrderByDescending(p => p.Value))
    Console.WriteLine($"  {name,-10} {count,5}");
