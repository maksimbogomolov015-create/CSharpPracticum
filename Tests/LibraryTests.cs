using CSharpPracticum.Tasks.Level3;
using Xunit;

namespace CSharpPracticum.Tests;

public class LibraryTests
{
    [Fact]
    public void Borrow_SetsBookUnavailable()
    {
        var lib = new Library();
        var book = new Book("A", "B");
        var reader = new Reader("R");
        lib.AddBook(book);
        lib.Borrow(book, reader);
        Assert.False(book.IsAvailable);
    }

    [Fact]
    public void Borrow_AlreadyBorrowed_Throws()
    {
        var lib = new Library();
        var book = new Book("A", "B");
        lib.AddBook(book);
        lib.Borrow(book, new Reader("R1"));
        Assert.Throws<InvalidOperationException>(() => lib.Borrow(book, new Reader("R2")));
    }

    [Fact]
    public void Borrow_Limit3_Throws()
    {
        var lib = new Library();
        var reader = new Reader("R");
        for (int i = 0; i < 3; i++)
        {
            var b = new Book($"B{i}", "A");
            lib.AddBook(b);
            lib.Borrow(b, reader);
        }
        var fourth = new Book("B3", "A");
        lib.AddBook(fourth);
        Assert.Throws<InvalidOperationException>(() => lib.Borrow(fourth, reader));
    }

    [Fact]
    public void Return_SetsBookAvailable()
    {
        var lib = new Library();
        var book = new Book("A", "B");
        var reader = new Reader("R");
        lib.AddBook(book);
        lib.Borrow(book, reader);
        lib.Return(book, reader);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public void Return_NotBorrowed_Throws()
    {
        var lib = new Library();
        var book = new Book("A", "B");
        var reader = new Reader("R");
        Assert.Throws<InvalidOperationException>(() => lib.Return(book, reader));
    }
}
