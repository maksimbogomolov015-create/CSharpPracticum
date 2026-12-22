using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(37)]
public sealed class Task37_FibMemoization : ITask
{
    public string Title => "Мемоизация Фибоначчи через Dictionary";
    public string Description => "Реализовать мемоизированную функцию Фибоначчи.";
    public string[] Requirements => new[]
    {
        "Обычная рекурсивная версия",
        "Мемоизированная с Dictionary<int, long>",
        "Замерить время на N = 30–35",
        "Вывести оба времени и разницу"
    };

    public void Run()
    {
        int n = 35;

        var sw = Stopwatch.StartNew();
        long plain = FibPlain(n);
        sw.Stop();
        long plainMs = sw.ElapsedMilliseconds;

        var memo = new Dictionary<int, long>();
        sw.Restart();
        long fast = FibMemo(n, memo);
        sw.Stop();
        long memoMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"N={n}: plain={plain} ({plainMs} ms), memo={fast} ({memoMs} ms)");
        Console.WriteLine($"Совпадают: {plain == fast}, разница: {plainMs - memoMs} ms");
    }

    private static long FibPlain(int n)
        => n <= 1 ? n : FibPlain(n - 1) + FibPlain(n - 2);

    private static long FibMemo(int n, Dictionary<int, long> memo)
    {
        if (n <= 1) return n;
        if (memo.TryGetValue(n, out long cached)) return cached;
        long value = FibMemo(n - 1, memo) + FibMemo(n - 2, memo);
        memo[n] = value;
        return value;
    }
}
