using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(19)]
public sealed class Task19_MyStackAndQueue : ITask
{
    public string Title => "Свой стек/очередь на массиве";
    public string Description => "Описание задания 19";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 19");
    }
}
