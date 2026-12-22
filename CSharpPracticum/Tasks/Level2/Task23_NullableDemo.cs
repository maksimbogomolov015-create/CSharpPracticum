using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(23)]
public sealed class Task23_NullableDemo : ITask
{
    public string Title => "Nullable-типы, ??, ?.";
    public string Description => "Описание задания 23";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 23");
    }
}
