using System;
using System.Text;

namespace Lab6;

internal sealed class Cat : IMeowable
{
    public string Name { get; }

    public Cat(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public override string ToString()
    {
        return $"кот: {Name}";
    }

    public void meow()
    {
        Meow(1);
    }

    public void Meow(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        var sound = new StringBuilder($"{Name}: мяу");
        var index = 1;

        for (; index < count; index++)
        {
            sound.Append("-мяу");
        }

        sound.Append('!');
        Console.WriteLine(sound.ToString());
    }
}
