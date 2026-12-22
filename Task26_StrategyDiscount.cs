using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(26)]
public sealed class Task26_StrategyDiscount : ITask
{
    public string Title => "Паттерн Стратегия (скидки)";
    public string Description => "Описание задания 26";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 26");
    }
}
