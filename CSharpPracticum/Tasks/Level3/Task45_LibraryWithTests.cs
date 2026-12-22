using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool IsAvailable { get; set; } = true;
    public Book(string title, string author) { Title = title; Author = author; }
}

public class Reader
{
    public string Name { get; }
    public List<Book> BorrowedBooks { get; } = new();
    public Reader(string name) => Name = name;
}

public class Library
{
    public List<Book> Books { get; } = new();

    public void AddBook(Book book) => Books.Add(book);

    public void Borrow(Book book, Reader reader)
    {
        if (!book.IsAvailable)
            throw new InvalidOperationException("Книга уже выдана");
        if (reader.BorrowedBooks.Count >= 3)
            throw new InvalidOperationException("Лимит: не больше 3 книг");
        book.IsAvailable = false;
        reader.BorrowedBooks.Add(book);
    }

    public void Return(Book book, Reader reader)
    {
        if (!reader.BorrowedBooks.Remove(book))
            throw new InvalidOperationException("Читатель не брал эту книгу");
        book.IsAvailable = true;
    }
}

[TaskInfo(45)]
public sealed class Task45_LibraryWithTests : ITask
{
    public string Title => "Мини-проект Библиотека + юнит-тесты";
    public string Description => "Классы библиотеки + тесты.";
    public string[] Requirements => new[]
    {
        "Book (Title, Author, IsAvailable)",
        "Reader (Name, BorrowedBooks)",
        "Library: выдача/возврат, лимит 3 книги",
        "Исключения при ошибках",
        "5+ юнит-тестов (xUnit/NUnit)"
    };

    public void Run()
    {
        var lib = new Library();
        var book = new Book("1984", "Оруэлл");
        var reader = new Reader("Анна");
        lib.AddBook(book);
        lib.Borrow(book, reader);
        Console.WriteLine($"{reader.Name} взяла '{book.Title}', доступна: {book.IsAvailable}");
        lib.Return(book, reader);
        Console.WriteLine($"Возврат: доступна: {book.IsAvailable}");
    }
}
