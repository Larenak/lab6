namespace Lab6;

internal sealed class Book
{
    public readonly string Title;

    public readonly string Author;

    public readonly int Year;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}
