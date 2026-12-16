namespace Lab6;

/// <summary>
/// Определяет получение вещественного значения и изменение
/// дроби.
/// </summary>
internal interface IFraction
{
    /// <summary>
    /// Возвращает результат деления числителя на знаменатель.
    /// </summary>
    /// <returns>Вещественное значение дроби.</returns>
    double GetValue();

    /// <summary>Устанавливает числитель дроби.</summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(long numerator);

    /// <summary>
    /// Устанавливает ненулевой знаменатель дроби.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    void SetDenominator(long denominator);
}
