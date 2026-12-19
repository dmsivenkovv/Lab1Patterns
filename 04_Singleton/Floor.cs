namespace BuildingElevator;

/// <summary>Этаж: содержит помещения и «знает» о лифте (единственном на здание).</summary>
public sealed class Floor
{
    public int Number { get; }
    public IReadOnlyList<Room> Rooms { get; }

    /// <summary>На каждом этаже — двери одного и того же лифта.</summary>
    public Elevator Elevator => Elevator.Instance;

    public Floor(int number, IEnumerable<Room> rooms)
    {
        Number = number;
        Rooms = rooms.ToList();
    }

    /// <summary>Вызвать лифт на этот этаж.</summary>
    public int CallElevator(bool verbose = true) => Elevator.GoTo(Number, verbose);
}
