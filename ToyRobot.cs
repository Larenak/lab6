using System;

namespace Lab6;

/// <summary>
/// Представляет игрушечного робота, который умеет мяукать.
/// </summary>
internal sealed class ToyRobot : IMeowable
{
    /// <inheritdoc />
    public void meow()
    {
        Console.WriteLine("Игрушечный робот: мяу!");
    }
}
