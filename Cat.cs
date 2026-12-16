using System;
using System.Text;

namespace Lab6;

/// <summary>Представляет кота, который может мяукать.</summary>
internal sealed class Cat : IMeowable
{
    /// <summary>Имя кота.</summary>
    public string Name { get; }

    /// <summary>Создаёт кота с указанным именем.</summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    /// Возвращает текстовое представление кота.
    /// </summary>
    /// <returns>Слово «кот» и имя кота.</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <inheritdoc />
    public void meow()
    {
        Meow(1);
    }

    /// <summary>
    /// Выводит заданное количество мяуканий в одной строке.
    /// </summary>
    /// <param name="count">Положительное число мяуканий.</param>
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
