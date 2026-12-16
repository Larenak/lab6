using System;

namespace Lab6;

internal sealed class ToyRobot : IMeowable
{
    public void meow()
    {
        Console.WriteLine("Игрушечный робот: мяу!");
    }
}
