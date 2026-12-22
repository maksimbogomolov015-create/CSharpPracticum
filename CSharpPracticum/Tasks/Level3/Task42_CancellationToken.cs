using CSharpPracticum.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(42)]
public sealed class Task42_CancellationToken : ITask
{
    public string Title => "CancellationToken — отмена через 2 сек";
    public string Description => "Реализовать долгую операцию с поддержкой отмены.";
    public string[] Requirements => new[]
    {
        "async Task LongOperationAsync(CancellationToken)",
        "Цикл с Task.Delay(500, token) 10 раз",
        "Отмена через 2 секунды через CancellationTokenSource",
        "Обработать OperationCanceledException"
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(2));

        try
        {
            await LongOperationAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операция отменена");
        }
    }

    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"Шаг {i + 1}");
        }
    }
}
