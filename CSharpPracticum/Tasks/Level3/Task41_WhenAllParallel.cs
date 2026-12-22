using CSharpPracticum.Common;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(41)]
public sealed class Task41_WhenAllParallel : ITask
{
    public string Title => "Task.WhenAll — параллельно 10 задач";
    public string Description => "Запустить 10 задач параллельно и сравнить с последовательным выполнением.";
    public string[] Requirements => new[]
    {
        "Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id",
        "Последовательный запуск 10 задач",
        "Параллельный через Task.WhenAll",
        "Замерить время Stopwatch, объяснить разницу"
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 10; i++) await WorkAsync(i);
        sw.Stop();
        long seqMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var tasks = Enumerable.Range(0, 10).Select(WorkAsync).ToArray();
        int[] results = await Task.WhenAll(tasks);
        sw.Stop();
        long parMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Последовательно: {seqMs} ms");
        Console.WriteLine($"Параллельно (WhenAll): {parMs} ms");
        Console.WriteLine($"Разница: {seqMs - parMs} ms");
        Console.WriteLine($"Результаты: {string.Join(", ", results)}");
        // Последовательно: 10 * 500 = 5000 ms.
        // Параллельно: все 10 задач ждут Delay одновременно — ~500 ms.
    }

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }
}
