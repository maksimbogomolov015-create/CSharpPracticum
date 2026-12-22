using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(39)]
public sealed class Task39_YieldEvenNumbers : ITask
{
    public string Title => "yield return — генератор чётных чисел";
    public string Description => "Реализовать генератор чётных чисел через yield return.";
    public string[] Requirements => new[]
    {
        "IEnumerable<int> GetEvenNumbers(int max)",
        "Именно yield return, без промежуточного списка",
        "Продемонстрировать в foreach",
        "Показать ленивость выполнения"
    };

    public void Run()
    {
        Console.WriteLine("Генератор чётных до 10:");
        foreach (int n in GetEvenNumbers(10))
            Console.WriteLine($"  Получено: {n}");
    }

    private static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 2; i <= max; i += 2)
        {
            Console.WriteLine($"[генератор] выдаю {i}");
            yield return i;
        }
    }
}
