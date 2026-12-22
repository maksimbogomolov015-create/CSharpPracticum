using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 1. Hello, World и текущая дата.</summary>
[TaskInfo(1, 1, "Hello, World + текущая дата")]
public sealed class Task01_HelloWorld : ITask
{
    public int Number => 1;
    public string Title => "Hello, World + текущая дата";
    public string Description => "Вывести приветствие и текущую дату в формате dd.MM.yyyy.";
    public string[] Requirements => new[]
    {
        "Использовать Console.WriteLine.",
        "Дату получить через DateTime.Now, отформатировать как dd.MM.yyyy.",
        "Вывести две строки: приветствие и дату."
    };
    public string Hint => "System.Console, System.DateTime.Now.ToString("dd.MM.yyyy")";

    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    }
}
