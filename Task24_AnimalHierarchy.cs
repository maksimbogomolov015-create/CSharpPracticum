using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(24)]
public sealed class Task24_AnimalHierarchy : ITask
{
    public string Title => "ООП: Animal - Dog/Cat/Bird";
    public string Description => "Описание задания 24";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 24");
    }
}
