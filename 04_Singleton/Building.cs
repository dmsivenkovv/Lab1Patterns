namespace BuildingElevator;

/// <summary>
/// Singleton: единственное здание в системе. Содержит этажи, этажи — помещения и лифт.
/// Приёмы те же, что и у лифта: sealed + private-конструктор + Lazy&lt;T&gt;.
/// </summary>
public sealed class Building
{
    private static readonly Lazy<Building> LazyInstance =
        new(() => new Building(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static Building Instance => LazyInstance.Value;

    public string Address => BuildingConfig.Address;
    public IReadOnlyList<Floor> Floors { get; }

    /// <summary>Лифт здания — тот же единственный экземпляр, что и у каждого этажа.</summary>
    public Elevator Elevator => Elevator.Instance;

    private Building()
    {
        var floors = new List<Floor>();
        for (int f = 1; f <= BuildingConfig.FloorsCount; f++)
        {
            var rooms = Enumerable.Range(1, BuildingConfig.RoomsPerFloor)
                .Select(r => new Room(f * 100 + r, f == 1 && r == 1 ? "Холл" : "Офис"));
            floors.Add(new Floor(f, rooms));
        }
        Floors = floors;
    }

    public Floor GetFloor(int number) =>
        number >= 1 && number <= Floors.Count
            ? Floors[number - 1]
            : throw new ArgumentOutOfRangeException(nameof(number), $"Этажа {number} нет в здании.");

    public void PrintStructure()
    {
        Console.WriteLine($"Здание: {Address}, этажей: {Floors.Count}");
        foreach (Floor floor in Floors.Reverse())
        {
            string rooms = string.Join(", ", floor.Rooms.Select(r => $"{r.Number} ({r.Purpose})"));
            string mark = floor.Elevator.CurrentFloor == floor.Number ? " [лифт здесь]" : "";
            Console.WriteLine($"  Этаж {floor.Number}: {rooms}{mark}");
        }
    }
}
