namespace Lab6;

/// <summary>
/// Хранит название, автора и год издания книги.
/// </summary>
internal sealed class Book
{
    /// <summary>Название книги.</summary>
    public readonly string Title;

    /// <summary>Автор книги.</summary>
    public readonly string Author;

    /// <summary>Год издания книги.</summary>
    public readonly int Year;

    /// <summary>Создаёт книгу с указанными данными.</summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Имя автора.</param>
    /// <param name="year">Год издания книги.</param>
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}
