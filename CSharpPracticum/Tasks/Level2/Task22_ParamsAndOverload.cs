using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(22)]
public sealed class Task22_ParamsAndOverload : ITask
{
    public string Title => "params-метод и перегрузка";
    public string Description => "Описание задания 22";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 22");
    }
}
