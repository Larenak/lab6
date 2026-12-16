using System;

namespace Lab6;

/// <summary>
/// Представляет дробь с положительным знаменателем.
/// </summary>
internal sealed class Fraction : IFraction, ICloneable
{
    private double? _cachedValue;

    /// <summary>Числитель дроби.</summary>
    public long Numerator { get; private set; }

    /// <summary>Положительный знаменатель дроби.</summary>
    public long Denominator { get; private set; }

    /// <summary>
    /// Создаёт дробь из числителя и ненулевого знаменателя.
    /// </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби.</param>
    public Fraction(long numerator, long denominator)
    {
        Numerator = numerator;
        SetDenominator(denominator);
    }

    /// <summary>Складывает две дроби.</summary>
    /// <param name="left">Первое слагаемое.</param>
    /// <param name="right">Второе слагаемое.</param>
    /// <returns>Новая дробь, равная сумме.</returns>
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

    /// <summary>Прибавляет целое число к дроби.</summary>
    /// <param name="left">Исходная дробь.</param>
    /// <param name="right">Целое слагаемое.</param>
    /// <returns>Новая дробь, равная сумме.</returns>
    public static Fraction operator +(Fraction left, int right)
    {
        return left + new Fraction(right, 1);
    }

    /// <summary>Вычитает вторую дробь из первой.</summary>
    /// <param name="left">Уменьшаемое.</param>
    /// <param name="right">Вычитаемое.</param>
    /// <returns>Новая дробь, равная разности.</returns>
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

    /// <summary>Вычитает целое число из дроби.</summary>
    /// <param name="left">Исходная дробь.</param>
    /// <param name="right">Целое вычитаемое.</param>
    /// <returns>Новая дробь, равная разности.</returns>
    public static Fraction operator -(Fraction left, int right)
    {
        return left - new Fraction(right, 1);
    }

    /// <summary>Перемножает две дроби.</summary>
    /// <param name="left">Первый множитель.</param>
    /// <param name="right">Второй множитель.</param>
    /// <returns>Новая дробь, равная произведению.</returns>
    public static Fraction operator *(
        Fraction left, Fraction right)
    {
        long numerator =
            checked(left.Numerator * right.Numerator);
        long denominator =
            checked(left.Denominator * right.Denominator);
        return new Fraction(numerator, denominator);
    }

    /// <summary>Умножает дробь на целое число.</summary>
    /// <param name="left">Исходная дробь.</param>
    /// <param name="right">Целый множитель.</param>
    /// <returns>Новая дробь, равная произведению.</returns>
    public static Fraction operator *(Fraction left, int right)
    {
        return left * new Fraction(right, 1);
    }

    /// <summary>Делит первую дробь на вторую.</summary>
    /// <param name="left">Делимое.</param>
    /// <param name="right">Ненулевой делитель.</param>
    /// <returns>Новая дробь, равная частному.</returns>
    /// <exception cref="DivideByZeroException">
    /// Делитель равен нулю.
    /// </exception>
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

    /// <summary>Делит дробь на целое число.</summary>
    /// <param name="left">Исходная дробь.</param>
    /// <param name="right">Ненулевое целое число.</param>
    /// <returns>Новая дробь, равная частному.</returns>
    /// <exception cref="DivideByZeroException">
    /// Делитель равен нулю.
    /// </exception>
    public static Fraction operator /(Fraction left, int right)
    {
        return left / new Fraction(right, 1);
    }

    /// <summary>
    /// Возвращает дробь в виде «числитель/знаменатель».
    /// </summary>
    /// <returns>Строковое представление дроби.</returns>
    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }

    /// <summary>
    /// Проверяет равенство числителей и знаменателей двух
    /// дробей.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>
    /// Истина, если оба поля дробей совпадают.
    /// </returns>
    public override bool Equals(object? obj)
    {
        return obj is Fraction other
            && Numerator == other.Numerator
            && Denominator == other.Denominator;
    }

    /// <summary>
    /// Вычисляет хеш-код по числителю и знаменателю.
    /// </summary>
    /// <returns>Хеш-код дроби.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    /// <summary>
    /// Создаёт отдельный объект с тем же числителем и
    /// знаменателем.
    /// </summary>
    /// <returns>Копия дроби.</returns>
    public object Clone()
    {
        return new Fraction(Numerator, Denominator);
    }

    /// <inheritdoc />
    public double GetValue()
    {
        _cachedValue ??= (double)Numerator / Denominator;
        return _cachedValue.Value;
    }

    /// <inheritdoc />
    public void SetNumerator(long numerator)
    {
        Numerator = numerator;
        _cachedValue = null;
    }

    /// <inheritdoc />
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
