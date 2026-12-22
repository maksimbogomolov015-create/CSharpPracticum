using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(25)]
public sealed class Task25_IShapeSort : ITask
{
    public string Title => "Интерфейс IShape и сортировка";
    public string Description => "Описание задания 25";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 25");
    }
}
