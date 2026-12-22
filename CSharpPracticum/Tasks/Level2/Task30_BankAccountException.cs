using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(30)]
public sealed class Task30_BankAccountException : ITask
{
    public string Title => "BankAccount и свой Exception";
    public string Description => "Описание задания 30";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 30");
    }
}
