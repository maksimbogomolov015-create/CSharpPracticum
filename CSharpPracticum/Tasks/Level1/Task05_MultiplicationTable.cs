using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(5)]
public sealed class Task05_MultiplicationTable : ITask
{
    public string Title => "Таблица умножения 10×10";
    public string Description => "Вывести таблицу умножения 10×10.";
    public string[] Requirements => new[]
    {
        "Вложенные циклы for",
        "Выровнять столбцы",
        "Заголовки приветствуются"
    };

    public void Run()
    {
        Console.Write("   ");
        for (int j = 1; j <= 10; j++) Console.Write($"{j,4}");
        Console.WriteLine();

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,2} ");
            for (int j = 1; j <= 10; j++) Console.Write($"{i * j,4}");
            Console.WriteLine();
        }
    }
}