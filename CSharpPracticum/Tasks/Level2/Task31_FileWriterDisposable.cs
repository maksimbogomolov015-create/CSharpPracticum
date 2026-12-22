using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(31)]
public sealed class Task31_FileWriterDisposable : ITask
{
    public string Title => "IDisposable и using";
    public string Description => "Описание задания 31";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 31");
    }
}
