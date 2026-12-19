using System.Collections.Concurrent;
using System.Text;
using BuildingElevator;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== 1. Структура здания ===");
Building.Instance.PrintStructure();

Console.WriteLine();
Console.WriteLine("=== 2. Здание и лифт — единственные экземпляры ===");
Building b1 = Building.Instance;
Building b2 = Building.Instance;
Console.WriteLine($"Building.Instance == Building.Instance: {ReferenceEquals(b1, b2)}");
Console.WriteLine($"Лифт здания == Elevator.Instance: {ReferenceEquals(b1.Elevator, Elevator.Instance)}");
Console.WriteLine($"Лифт на каждом этаже тот же самый: {b1.Floors.All(f => ReferenceEquals(f.Elevator, Elevator.Instance))}");

Console.WriteLine();
Console.WriteLine("=== 3. Работа лифта ===");
Console.WriteLine("Вызов лифта на 7 этаж:");
b1.GetFloor(7).CallElevator();
Console.WriteLine("Вызов лифта на 2 этаж (с другого этажа — лифт всё равно один):");
b1.GetFloor(2).CallElevator();
Console.WriteLine("Вызов на 2 этаж ещё раз:");
b1.GetFloor(2).CallElevator();
Console.WriteLine($"Лифт сейчас на {Elevator.Instance.CurrentFloor}-м этаже, поездок: {Elevator.Instance.TripsCount}");

try
{
    Elevator.Instance.GoTo(15);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine("Ошибка: " + ex.Message.Split('\n')[0]);
}

Console.WriteLine();
Console.WriteLine("=== 4. Потокобезопасность: 1000 параллельных обращений ===");
var buildings = new ConcurrentBag<Building>();
var elevators = new ConcurrentBag<Elevator>();
Parallel.For(0, 1000, _ =>
{
    buildings.Add(Building.Instance);
    elevators.Add(Elevator.Instance);
});
Console.WriteLine($"Различных экземпляров Building: {buildings.Distinct().Count()}");
Console.WriteLine($"Различных экземпляров Elevator: {elevators.Distinct().Count()}");

Console.WriteLine();
Console.WriteLine("=== 5. Параллельные вызовы лифта (lock внутри лифта) ===");
int before = Elevator.Instance.TripsCount;
int totalDistance = 0;
Parallel.For(1, BuildingConfig.FloorsCount + 1, floor =>
    Interlocked.Add(ref totalDistance, Building.Instance.GetFloor(floor).CallElevator(verbose: false)));
Console.WriteLine($"Выполнено поездок: {Elevator.Instance.TripsCount - before} (вызов на текущий этаж поездкой не считается), " +
                  $"итоговый этаж лифта: {Elevator.Instance.CurrentFloor} (зависит от порядка потоков), пройдено этажей: {totalDistance}");
Console.WriteLine("Лифт не «раздвоился»: все потоки ездили на одном и том же экземпляре, поездки шли строго по очереди.");
