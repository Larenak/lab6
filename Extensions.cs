using System.Collections.Generic;

namespace Lab6;

internal static class Extensions
{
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
