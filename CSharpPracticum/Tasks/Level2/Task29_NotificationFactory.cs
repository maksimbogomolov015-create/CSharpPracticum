using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(29)]
public sealed class Task29_NotificationFactory : ITask
{
    public string Title => "Паттерн Фабрика (уведомления)";
    public string Description => "Описание задания 29";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 29");
    }
}
