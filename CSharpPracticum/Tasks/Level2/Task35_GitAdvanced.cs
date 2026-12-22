using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(35)]
public sealed class Task35_GitAdvanced : ITask
{
    public string Title => "Git: .gitignore, PR, rebase";
    public string Description => "Описание задания 35";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 35");
    }
}
