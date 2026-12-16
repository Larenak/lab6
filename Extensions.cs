using System.Collections.Generic;

namespace Lab6;

/// <summary>
/// Содержит расширяющие методы для строк и списков чисел.
/// </summary>
internal static class Extensions
{
    /// <summary>
    /// Сравнивает символы строки от краёв к середине.
    /// </summary>
    /// <param name="text">Строка для проверки.</param>
    /// <returns>
    /// Истина, если строка одинаково читается в обоих
    /// направлениях.
    /// </returns>
    public static bool IsPalindrome(this string text)
    {
        var left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            if (text[left] != text[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>Складывает чётные элементы списка.</summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов.</returns>
    public static long SumEven(this List<int> numbers)
    {
        var sum = 0L;
        var index = 0;
        int number;

        for (; index < numbers.Count; index++)
        {
            number = numbers[index];
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        return sum;
    }
}
