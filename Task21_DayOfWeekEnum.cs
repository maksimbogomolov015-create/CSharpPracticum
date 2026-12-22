using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(21)]
public sealed class Task21_DayOfWeekEnum : ITask
{
    public string Title => "enum дни недели";
    public string Description => "Описание задания 21";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 21");
    }
}
