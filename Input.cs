using System;
using System.IO;

namespace Lab6;

internal static class Input
{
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

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()
            ?? throw new EndOfStreamException();
    }
}
