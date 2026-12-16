using System;

namespace Lab6;

internal sealed class Fraction : IFraction, ICloneable
{
    private double? _cachedValue;

    public long Numerator { get; private set; }

    public long Denominator { get; private set; }

    public Fraction(long numerator, long denominator)
    {
        Numerator = numerator;
        SetDenominator(denominator);
    }

    public static Fraction operator +(
        Fraction left, Fraction right)
    {
        long numerator = checked(
            left.Numerator * right.Denominator
            + right.Numerator * left.Denominator);
        long denominator =
            checked(left.Denominator * right.Denominator);
        return new Fraction(numerator, denominator);
    }

    public static Fraction operator +(Fraction left, int right)
    {
        return left + new Fraction(right, 1);
    }

    public static Fraction operator -(
        Fraction left, Fraction right)
    {
        long numerator = checked(
            left.Numerator * right.Denominator
            - right.Numerator * left.Denominator);
        long denominator =
            checked(left.Denominator * right.Denominator);
        return new Fraction(numerator, denominator);
    }

    public static Fraction operator -(Fraction left, int right)
    {
        return left - new Fraction(right, 1);
    }

    public static Fraction operator *(
        Fraction left, Fraction right)
    {
        long numerator =
            checked(left.Numerator * right.Numerator);
        long denominator =
            checked(left.Denominator * right.Denominator);
        return new Fraction(numerator, denominator);
    }

    public static Fraction operator *(Fraction left, int right)
    {
        return left * new Fraction(right, 1);
    }

    public static Fraction operator /(
        Fraction left, Fraction right)
    {
        if (right.Numerator == 0)
        {
            throw new DivideByZeroException(
                "Делитель должен быть отличен от нуля.");
        }

        long numerator =
            checked(left.Numerator * right.Denominator);
        long denominator =
            checked(left.Denominator * right.Numerator);
        return new Fraction(numerator, denominator);
    }

    public static Fraction operator /(Fraction left, int right)
    {
        return left / new Fraction(right, 1);
    }

    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Fraction other
            && Numerator == other.Numerator
            && Denominator == other.Denominator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public object Clone()
    {
        return new Fraction(Numerator, Denominator);
    }

    public double GetValue()
    {
        _cachedValue ??= (double)Numerator / Denominator;
        return _cachedValue.Value;
    }

    public void SetNumerator(long numerator)
    {
        Numerator = numerator;
        _cachedValue = null;
    }

    public void SetDenominator(long denominator)
    {
        ArgumentOutOfRangeException.ThrowIfZero(denominator);

        if (denominator < 0)
        {
            denominator = checked(-denominator);
            Numerator = checked(-Numerator);
        }

        Denominator = denominator;
        _cachedValue = null;
    }
}
