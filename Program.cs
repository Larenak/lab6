using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lab6;

/// <summary>
/// Показывает меню и запускает задачи лабораторной работы.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Запускает приложение и обрабатывает выбор пользователя.
    /// </summary>
    public static void Main()
    {
        if (OperatingSystem.IsWindows()
            && !Console.IsInputRedirected)
        {
            Console.InputEncoding = Encoding.Unicode;
        }
        else
        {
            Console.InputEncoding = Encoding.UTF8;
        }

        Console.OutputEncoding = Encoding.UTF8;
        ShowMenu();

        int option;
        int left;
        int right;
        int result;

        try
        {
            while (true)
            {
                Console.WriteLine();
                option = Input.ReadInt(
                    "Выберите пункт меню (0–13): ", 0, 13);
                Console.WriteLine();

                try
                {
                    switch (option)
                    {
                        case 0:
                            Console.WriteLine("До свидания!");
                            return;
                        case 1:
                            RunDelegates();
                            break;
                        case 2:
                            Console.WriteLine(
                                "Делегат как параметр");
                            left = Input.ReadInt("Число 1: ");
                            right = Input.ReadInt("Число 2: ");
                            result = Calculator.Calculate(
                                left, right, Calculator.Add);
                            PrintCalculation(
                                left, right, '+', result);
                            result = Calculator.Calculate(
                                left, right,
                                Calculator.Subtract);
                            PrintCalculation(
                                left, right, '-', result);
                            result = Calculator.Calculate(
                                left, right,
                                Calculator.Multiply);
                            PrintCalculation(
                                left, right, '*', result);
                            break;
                        case 3:
                            RunPalindrome();
                            break;
                        case 4:
                            RunEvenSum();
                            break;
                        case 5:
                            RunBook();
                            break;
                        case 6:
                            RunCoordinates();
                            break;
                        case 7:
                            RunCat();
                            break;
                        case 8:
                            RunMeowingGroup();
                            break;
                        case 9:
                            RunMeowCounter();
                            break;
                        case 10:
                            RunFractionOperations();
                            break;
                        case 11:
                            RunFractionComparison();
                            break;
                        case 12:
                            RunFractionClone();
                            break;
                        case 13:
                            RunFractionCache();
                            break;
                    }
                }
                catch (OverflowException)
                {
                    Console.WriteLine(
                        "Результат слишком велик по модулю. "
                        + "Введите числа поменьше при повторе.");
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            Console.WriteLine("Ввод завершён. До свидания!");
        }
    }

    /// <summary>Выводит список задач и команды выхода.</summary>
    private static void ShowMenu()
    {
        Console.WriteLine("""
            Лабораторная работа № 6
            1. Калькулятор: базовый делегат
            2. Калькулятор: делегат как параметр
            3. Проверка палиндрома
            4. Сумма чётных чисел списка
            5. Анонимный объект из книги
            6. Массив из пяти случайных точек
            7. Кот мяукает
            8. Группа мяукающих объектов
            9. Подсчёт мяуканий кота
            10. Арифметика дробей
            11. Сравнение дробей
            12. Клонирование дроби
            13. Вещественное значение и кэш дроби
            0. Выход
            """);
    }

    /// <summary>
    /// Создаёт и вызывает три делегата калькулятора.
    /// </summary>
    private static void RunDelegates()
    {
        Console.WriteLine("Калькулятор: базовый делегат");
        int left = Input.ReadInt("Первое число: ");
        int right = Input.ReadInt("Второе число: ");
        MathOperation add = Calculator.Add;
        MathOperation subtract = Calculator.Subtract;
        MathOperation multiply = Calculator.Multiply;

        PrintCalculation(left, right, '+', add(left, right));
        PrintCalculation(
            left, right, '-', subtract(left, right));
        PrintCalculation(
            left, right, '*', multiply(left, right));
    }

    /// <summary>
    /// Выводит пример вычисления с результатом.
    /// </summary>
    /// <param name="left">Первое число.</param>
    /// <param name="right">Второе число.</param>
    /// <param name="sign">Знак операции.</param>
    /// <param name="result">Результат вычисления.</param>
    private static void PrintCalculation(
        int left, int right, char sign, int result)
    {
        string second = right < 0 ? $"({right})" : $"{right}";
        Console.WriteLine($"{left} {sign} {second} = {result}");
    }

    /// <summary>
    /// Проверяет, является ли введённая строка палиндромом.
    /// </summary>
    private static void RunPalindrome()
    {
        Console.WriteLine("Проверка палиндрома");
        Console.WriteLine("Регистр букв и пробелы учитываются.");
        string text = Input.ReadText("Введите строку: ");

        if (text.IsPalindrome())
        {
            Console.WriteLine($"«{text}» — палиндром.");
        }
        else
        {
            Console.WriteLine($"«{text}» — не палиндром.");
        }
    }

    /// <summary>
    /// Считывает список чисел и выводит сумму его чётных
    /// элементов.
    /// </summary>
    private static void RunEvenSum()
    {
        Console.WriteLine("Сумма чётных чисел списка");
        int count = Input.ReadInt("Сколько чисел в списке? ", 0);
        List<int> numbers = [];
        var index = 0;

        for (; index < count; index++)
        {
            numbers.Add(Input.ReadInt($"Число {index + 1}: "));
        }

        long sum = numbers.SumEven();
        Console.WriteLine($"Сумма чётных чисел: {sum}");
    }

    /// <summary>
    /// Создаёт книгу и выводит данные из анонимного объекта.
    /// </summary>
    private static void RunBook()
    {
        Console.WriteLine("Анонимный объект из книги");
        string title = Input.ReadText("Название книги: ").Trim();
        string author = Input.ReadText("Автор: ").Trim();
        int year = Input.ReadInt("Год издания: ", 1, 9999);
        var book = new Book(title, author, year);
        var bookInfo = new { book.Title, book.Author };

        Console.WriteLine($"Название: {bookInfo.Title}");
        Console.WriteLine($"Автор: {bookInfo.Author}");
    }

    /// <summary>
    /// Генерирует и выводит массив из пяти анонимных объектов с
    /// координатами.
    /// </summary>
    private static void RunCoordinates()
    {
        Console.WriteLine("Массив из пяти случайных точек");
        int minimum = Input.ReadInt("Минимальная координата: ");
        int maximum = Input.ReadInt(
            "Максимальная координата: ", minimum);
        Random random = Random.Shared;
        long limit = maximum + 1L;
        var points = new[]
        {
            new { X = random.NextInt64(minimum, limit),
                Y = random.NextInt64(minimum, limit) },
            new { X = random.NextInt64(minimum, limit),
                Y = random.NextInt64(minimum, limit) },
            new { X = random.NextInt64(minimum, limit),
                Y = random.NextInt64(minimum, limit) },
            new { X = random.NextInt64(minimum, limit),
                Y = random.NextInt64(minimum, limit) },
            new { X = random.NextInt64(minimum, limit),
                Y = random.NextInt64(minimum, limit) }
        };
        var index = 0;

        for (; index < points.Length; index++)
        {
            Console.WriteLine($"Точка {index + 1}: "
                + $"X = {points[index].X}, "
                + $"Y = {points[index].Y}");
        }
    }

    /// <summary>
    /// Создаёт кота и просит его помяукать один и три раза.
    /// </summary>
    private static void RunCat()
    {
        Console.WriteLine("Кот мяукает");
        string name = Input.ReadText(
            "Имя кота (Enter — Барсик): ", "Барсик").Trim();
        var cat = new Cat(name);

        Console.WriteLine(cat.ToString());
        cat.meow();
        cat.Meow(3);
    }

    /// <summary>
    /// Вызывает мяуканье двух котов и игрушечного робота.
    /// </summary>
    private static void RunMeowingGroup()
    {
        Console.WriteLine("Группа мяукающих объектов");
        string first = Input.ReadText("Имя кота 1: ").Trim();
        string second = Input.ReadText("Имя кота 2: ").Trim();
        IMeowable[] group =
        [
            new Cat(first), new Cat(second), new ToyRobot()
        ];

        MakeAllMeow(group);
    }

    /// <summary>
    /// Передаёт кота через счётчик и выводит число мяуканий
    /// кота.
    /// </summary>
    private static void RunMeowCounter()
    {
        Console.WriteLine("Подсчёт мяуканий кота");
        string name = Input.ReadText("Имя кота: ").Trim();
        var cat = new Cat(name);
        var counter = new MeowCounter(cat);
        IMeowable[] group =
        [
            counter, counter, new ToyRobot(),
            counter, counter, counter
        ];

        MakeAllMeow(group);
        Console.WriteLine(
            $"Кот {cat.Name} мяукал {counter.Count} раз.");
    }

    /// <summary>
    /// Вызывает мяуканье у каждого объекта из переданного
    /// набора.
    /// </summary>
    /// <param name="group">Набор мяукающих объектов.</param>
    private static void MakeAllMeow(IMeowable[] group)
    {
        var index = 0;

        for (; index < group.Length; index++)
        {
            group[index].meow();
        }
    }

    /// <summary>
    /// Показывает восемь перегрузок операторов и вычисляет
    /// выражение с тремя дробями.
    /// </summary>
    private static void RunFractionOperations()
    {
        Console.WriteLine("Арифметика дробей");
        Fraction first = ReadFraction("Первая дробь");
        Fraction second = ReadFraction(
            "Вторая дробь (делитель)", allowZero: false);
        Fraction third = ReadFraction(
            "Третья дробь (делитель)", allowZero: false);
        int number = Input.ReadInt(
            "Целое число для операций: ", allowZero: false);

        Console.WriteLine(
            $"{first} + {second} = {first + second}");
        Console.WriteLine(
            $"{first} - {second} = {first - second}");
        Console.WriteLine(
            $"{first} * {second} = {first * second}");
        Console.WriteLine(
            $"{first} / {second} = {first / second}");
        Console.WriteLine(
            $"{first} + ({number}) = {first + number}");
        Console.WriteLine(
            $"{first} - ({number}) = {first - number}");
        Console.WriteLine(
            $"{first} * ({number}) = {first * number}");
        Console.WriteLine(
            $"{first} / ({number}) = {first / number}");
        Fraction result = (first + second) / third - 5;
        Console.WriteLine($"({first} + {second}) / {third} - 5 "
            + $"= {result}");
    }

    /// <summary>
    /// Читает две дроби и сравнивает значения их полей.
    /// </summary>
    private static void RunFractionComparison()
    {
        Console.WriteLine("Сравнение числителей и знаменателей");
        Fraction first = ReadFraction("Первая дробь");
        Fraction second = ReadFraction("Вторая дробь");

        if (first.Equals(second))
        {
            Console.WriteLine(
                $"Дроби {first} и {second} совпадают.");
        }
        else
        {
            Console.WriteLine(
                $"Дроби {first} и {second} различаются.");
        }
    }

    /// <summary>
    /// Создаёт через ICloneable копию дроби и проверяет её
    /// отдельно от оригинала.
    /// </summary>
    private static void RunFractionClone()
    {
        Console.WriteLine("Клонирование дроби");
        Fraction original = ReadFraction("Исходная дробь");
        ICloneable cloneable = original;
        var copy = (Fraction)cloneable.Clone();
        int numerator = Input.ReadInt("Новый числитель копии: ");

        Console.WriteLine(
            $"Оригинал: {original}. Копия: {copy}.");
        string sameFields = original.Equals(copy) ? "да" : "нет";
        Console.WriteLine($"Совпадают по полям: {sameFields}.");
        copy.SetNumerator(numerator);
        Console.WriteLine(
            $"После изменения копии: {original} и {copy}.");
    }

    /// <summary>
    /// Показывает чтение вещественного значения до и после
    /// изменения дроби.
    /// </summary>
    private static void RunFractionCache()
    {
        Console.WriteLine("Вещественное значение и кэш дроби");
        Fraction fraction = ReadFraction("Исходная дробь");
        IFraction editable = fraction;

        Console.WriteLine($"{fraction} = {editable.GetValue()}");
        Console.WriteLine(
            $"Повторное чтение из кэша: {editable.GetValue()}");

        int numerator = Input.ReadInt("Новый числитель: ");
        editable.SetNumerator(numerator);
        Console.WriteLine("После изменения числителя:");
        Console.WriteLine($"{fraction} = {editable.GetValue()}");

        int denominator = Input.ReadInt(
            "Новый знаменатель: ", allowZero: false);
        editable.SetDenominator(denominator);
        Console.WriteLine("После изменения знаменателя:");
        Console.WriteLine($"{fraction} = {editable.GetValue()}");
        Console.WriteLine(
            $"Повторное чтение из кэша: {editable.GetValue()}");
    }

    /// <summary>
    /// Читает числитель и знаменатель и создаёт дробь.
    /// </summary>
    /// <param name="label">
    /// Название дроби для пользователя.
    /// </param>
    /// <param name="allowZero">
    /// Разрешён ли нулевой числитель.
    /// </param>
    /// <returns>Дробь из введённых значений.</returns>
    private static Fraction ReadFraction(
        string label, bool allowZero = true)
    {
        Console.WriteLine($"{label}:");
        int numerator = Input.ReadInt(
            "  Числитель: ", allowZero: allowZero);
        int denominator = Input.ReadInt(
            "  Знаменатель: ", allowZero: false);
        return new Fraction(numerator, denominator);
    }
}
