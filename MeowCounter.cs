namespace Lab6;

internal sealed class MeowCounter : IMeowable
{
    private readonly IMeowable _animal;

    public int Count { get; private set; }

    public MeowCounter(IMeowable animal)
    {
        _animal = animal;
    }

    public void meow()
    {
        _animal.meow();
        Count++;
    }
}
