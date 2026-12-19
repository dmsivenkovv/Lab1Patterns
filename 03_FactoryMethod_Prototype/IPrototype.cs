namespace FigureSpawner;

/// <summary>Prototype: объект умеет создавать собственную копию.</summary>
public interface IPrototype<out T>
{
    T Clone();
}
