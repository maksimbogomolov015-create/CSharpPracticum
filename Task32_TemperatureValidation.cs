using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(32)]
public sealed class Task32_TemperatureValidation : ITask
{
    public string Title => "Свойства с валидацией (Temperature)";
    public string Description => "Описание задания 32";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 32");
    }
}
