using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Методы расширения для string.</summary>
public static class StringExtensions
{
    /// <summary>Переворачивает строку.</summary>
    public static string ReverseString(this string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var sb = new StringBuilder(input.Length);
        for (int i = input.Length - 1; i >= 0; i--) sb.Append(input[i]);
        return sb.ToString();
    }

    /// <summary>Проверяет, является ли строка палиндромом.</summary>
    public static bool IsPalindrome(this string input)
    {
        if (string.IsNullOrEmpty(input)) return true;
        var clean = new StringBuilder(input.Length);
        foreach (char c in input)
            if (char.IsLetterOrDigit(c)) clean.Append(char.ToLowerInvariant(c));
        int l = 0, r = clean.Length - 1;
        while (l < r)
        {
            if (clean[l] != clean[r]) return false;
            l++; r--;
        }
        return true;
    }

    /// <summary>Считает количество слов в строке.</summary>
    public static int WordCount(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return 0;
        return input.Split(new[] { ' ', '	', '', '
', ',', '.', '!', '?', ';', ':' },
            StringSplitOptions.RemoveEmptyEntries).Length;
    }
}

/// <summary>Задание 16. Методы расширения для string.</summary>
[TaskInfo(16, 2, "Методы расширения для string")]
public sealed class Task16_StringExtensions : ITask
{
    public int Number => 16;
    public string Title => "Методы расширения для string";
    public string Description => "Реализовать extension-методы IsPalindrome, WordCount и ReverseString.";
    public string[] Requirements => new[]
    {
        "Статический класс StringExtensions.",
        "Методы public static с первым параметром this string.",
        "Продемонстрировать на 2–3 строках."
    };
    public string Hint => "public static class StringExtensions";

    public void Run()
    {
        string[] samples = { "abc", "А роза упала на лапу Азора", "C# — отличный язык!" };
        foreach (string s in samples)
        {
            Console.WriteLine($""{s}":");
            Console.WriteLine($"  ReverseString() = "{s.ReverseString()}"");
            Console.WriteLine($"  IsPalindrome()  = {s.IsPalindrome()}");
            Console.WriteLine($"  WordCount()     = {s.WordCount()}");
        }
    }
}
