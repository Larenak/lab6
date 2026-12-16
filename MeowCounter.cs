namespace Lab6;

/// <summary>Подсчитывает мяуканья обёрнутого объекта.</summary>
internal sealed class MeowCounter : IMeowable
{
    private readonly IMeowable _animal;

    /// <summary>Количество выполненных мяуканий.</summary>
    public int Count { get; private set; }

    /// <summary>
    /// Создаёт счётчик для указанного объекта.
    /// </summary>
    /// <param name="animal">
    /// Объект, чьи мяуканья нужно считать.
    /// </param>
    public MeowCounter(IMeowable animal)
    {
        _animal = animal;
    }

    /// <inheritdoc />
    public void meow()
    {
        _animal.meow();
        Count++;
    }
}
