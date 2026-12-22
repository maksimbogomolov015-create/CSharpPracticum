using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(12)]
public sealed class Task12_Palindrome : ITask
{
    public string Title => "Палиндром (без учёта регистра/пробелов)";
    public string Description => "Проверить, является ли строка палиндромом.";
    public string[] Requirements => new[]
    {
        "Игнорировать регистр",
        "Игнорировать пробелы и пунктуацию",
        "Без LINQ Reverse",
        "Пустая строка и строка из 1 символа — палиндром"
    };

    public void Run()
    {
        string s = ConsoleHelper.ReadString("Введите строку: ");
        Console.WriteLine($"Палиндром: {IsPalindrome(s)}");
    }

    private static bool IsPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(s[left])) left++;
            while (left < right && !char.IsLetterOrDigit(s[right])) right--;

            if (char.ToLowerInvariant(s[left]) != char.ToLowerInvariant(s[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }
}