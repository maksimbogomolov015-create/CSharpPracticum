using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(33)]
public sealed class Task33_LinqEmployees : ITask
{
    public string Title => "LINQ: сотрудники";
    public string Description => "Описание задания 33";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 33");
    }
}
