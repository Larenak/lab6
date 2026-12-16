namespace Lab6;

/// <summary>
/// Описывает операцию над двумя целыми числами.
/// </summary>
/// <param name="left">Первое число.</param>
/// <param name="right">Второе число.</param>
/// <returns>Результат операции.</returns>
internal delegate int MathOperation(int left, int right);

/// <summary>
/// Содержит операции целочисленного калькулятора.
/// </summary>
internal static class Calculator
{
    /// <summary>Складывает два числа.</summary>
    /// <param name="left">Первое слагаемое.</param>
    /// <param name="right">Второе слагаемое.</param>
    /// <returns>Сумма чисел.</returns>
    public static int Add(int left, int right)
    {
        return checked(left + right);
    }

    /// <summary>Вычитает второе число из первого.</summary>
    /// <param name="left">Уменьшаемое.</param>
    /// <param name="right">Вычитаемое.</param>
    /// <returns>Разность чисел.</returns>
    public static int Subtract(int left, int right)
    {
        return checked(left - right);
    }

    /// <summary>Умножает два числа.</summary>
    /// <param name="left">Первый множитель.</param>
    /// <param name="right">Второй множитель.</param>
    /// <returns>Произведение чисел.</returns>
    public static int Multiply(int left, int right)
    {
        return checked(left * right);
    }

    /// <summary>
    /// Вызывает переданную арифметическую операцию.
    /// </summary>
    /// <param name="left">Первое число.</param>
    /// <param name="right">Второе число.</param>
    /// <param name="operation">
    /// Делегат арифметической операции.
    /// </param>
    /// <returns>Результат вызова делегата.</returns>
    public static int Calculate(
        int left, int right, MathOperation operation)
    {
        return operation(left, right);
    }
}
