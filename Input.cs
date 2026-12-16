using System;
using System.IO;

namespace Lab6;

/// <summary>Читает и проверяет данные из консоли.</summary>
internal static class Input
{
    /// <summary>
    /// Запрашивает целое число, пока пользователь не введёт
    /// допустимое значение.
    /// </summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <param name="minimum">
    /// Минимальное допустимое значение.
    /// </param>
    /// <param name="maximum">
    /// Максимальное допустимое значение.
    /// </param>
    /// <param name="allowZero">Разрешён ли ввод нуля.</param>
    /// <returns>Проверенное целое число.</returns>
    public static int ReadInt(
        string prompt,
        int minimum = int.MinValue,
        int maximum = int.MaxValue,
        bool allowZero = true)
    {
        int number;

        while (true)
        {
            if (!int.TryParse(ReadLine(prompt), out number))
            {
                Console.WriteLine(
                    $"Введите целое от {int.MinValue} до "
                    + $"{int.MaxValue}.");
            }
            else if (number < minimum || number > maximum)
            {
                Console.WriteLine(
                    $"Введите число от {minimum} до {maximum}.");
            }
            else if (number == 0 && !allowZero)
            {
                Console.WriteLine("Введите ненулевое число.");
            }
            else
            {
                return number;
            }
        }
    }

    /// <summary>
    /// Запрашивает строку, содержащую хотя бы один непробельный
    /// символ.
    /// </summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <param name="defaultValue">
    /// Значение, выбираемое нажатием Enter, если оно задано.
    /// </param>
    /// <returns>
    /// Введённый текст или значение по умолчанию.
    /// </returns>
    public static string ReadText(
        string prompt, string? defaultValue = null)
    {
        string text;

        while (true)
        {
            text = ReadLine(prompt);
            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            if (text.Length == 0 && defaultValue is not null)
            {
                return defaultValue;
            }

            Console.WriteLine("Введите непустую строку.");
        }
    }

    /// <summary>
    /// Показывает приглашение и читает строку из консоли.
    /// </summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <returns>Введённая строка.</returns>
    /// <exception cref="EndOfStreamException">
    /// Ввод завершён до чтения строки.
    /// </exception>
    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()
            ?? throw new EndOfStreamException();
    }
}
