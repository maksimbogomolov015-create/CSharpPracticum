using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(7)]
public sealed class Task07_ReverseString : ITask
{
    public string Title => "Реверс строки без LINQ";
    public string Description => "Перевернуть введённую строку.";
    public string[] Requirements => new[]
    {
        "Без Array.Reverse и LINQ",
        "Через цикл for или char[] и swap",
        "Пустая строка и строка из 1 символа — корректно"
    };

    public void Run()
    {
        string s = ConsoleHelper.ReadString("Введите строку: ");
        Console.WriteLine($"Результат: {Reverse(s)}");
    }

    private static string Reverse(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;

        char[] chars = s.ToCharArray();
        for (int i = 0, j = chars.Length - 1; i < j; i++, j--)
            (chars[i], chars[j]) = (chars[j], chars[i]);

        return new string(chars);
    }
}