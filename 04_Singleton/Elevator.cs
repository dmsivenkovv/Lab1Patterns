namespace BuildingElevator;

/// <summary>
/// Singleton: единственный лифт на всё здание.
/// Гарантии единственности:
///  • sealed — нельзя создать наследника (он мог бы обойти ограничение);
///  • private-конструктор — нельзя вызвать new Elevator() снаружи;
///  • Lazy&lt;T&gt; — потокобезопасная ленивая инициализация (ровно один экземпляр даже при гонке потоков);
///  • нет публичных методов клонирования/копирования.
/// </summary>
public sealed class Elevator
{
    private static readonly Lazy<Elevator> LazyInstance =
        new(() => new Elevator(), LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly object _sync = new();

    public static Elevator Instance => LazyInstance.Value;

    public int CurrentFloor { get; private set; } = 1;
    public int TripsCount { get; private set; }

    private Elevator() { }

    /// <summary>Едет на указанный этаж, возвращает число пройденных этажей.</summary>
    public int GoTo(int floor, bool verbose = true)
    {
        if (floor < 1 || floor > BuildingConfig.FloorsCount)
            throw new ArgumentOutOfRangeException(nameof(floor),
                $"В здании этажи с 1 по {BuildingConfig.FloorsCount}.");

        lock (_sync) // лифт один, поэтому поездки выполняются строго по очереди
        {
            int from = CurrentFloor;
            int distance = Math.Abs(floor - from);
            if (distance == 0)
            {
                if (verbose) Console.WriteLine($"  Лифт уже на {floor}-м этаже, двери открыты.");
                return 0;
            }

            if (verbose)
            {
                string arrow = floor > from ? "вверх" : "вниз";
                var path = Enumerable.Range(0, distance + 1)
                    .Select(i => floor > from ? from + i : from - i);
                Console.WriteLine($"  Лифт едет {arrow}: {string.Join(" → ", path)}");
            }

            CurrentFloor = floor;
            TripsCount++;
            return distance;
        }
    }
}
