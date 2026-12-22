using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(9)]
public sealed class Task09_ArrayStats : ITask
{
    public string Title => "Массивы: min/max/sum/avg";
    public string Description => "Для массива найти минимум, максимум, сумму и среднее.";
    public string[] Requirements => new[]
    {
        "Массив из 20 случайных чисел 1–100",
        "Без LINQ",
        "4 отдельных метода",
        "Пустой массив — не падать"
    };

    public void Run()
    {
        int[] data = CreateRandomArray(20);
        Console.WriteLine("Массив: " + string.Join(", ", data));
        Console.WriteLine($"Min: {FindMin(data)}");
        Console.WriteLine($"Max: {FindMax(data)}");
        Console.WriteLine($"Sum: {FindSum(data)}");
        Console.WriteLine($"Avg: {FindAvg(data):F2}");
        Console.WriteLine($"Пустой: min={FindMin(Array.Empty<int>())}, avg={FindAvg(Array.Empty<int>())}");
    }

    private static int[] CreateRandomArray(int size)
    {
        var rnd = new Random();
        var arr = new int[size];
        for (int i = 0; i < size; i++) arr[i] = rnd.Next(1, 101);
        return arr;
    }

    private static int FindMin(int[] a)
    {
        if (a.Length == 0) return 0;
        int min = a[0];
        foreach (int x in a) if (x < min) min = x;
        return min;
    }

    private static int FindMax(int[] a)
    {
        if (a.Length == 0) return 0;
        int max = a[0];
        foreach (int x in a) if (x > max) max = x;
        return max;
    }

    private static int FindSum(int[] a)
    {
        int sum = 0;
        foreach (int x in a) sum += x;
        return sum;
    }

    private static double FindAvg(int[] a)
        => a.Length == 0 ? 0 : (double)FindSum(a) / a.Length;
}