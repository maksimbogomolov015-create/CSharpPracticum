using CSharpPracticum.Common;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(10)]
public sealed class Task10_Sorts : ITask
{
    public string Title => "Сортировка пузырьком + вставками";
    public string Description => "Отсортировать массив двумя алгоритмами и замерить время.";
    public string[] Requirements => new[]
    {
        "BubbleSort и InsertionSort — отдельными методами",
        "Без LINQ и Array.Sort",
        "Stopwatch на 10 000 элементов",
        "Вывести оба времени"
    };

    public void Run()
    {
        const int size = 10_000;
        int[] source = CreateRandomArray(size);

        int[] bubble = (int[])source.Clone();
        int[] insertion = (int[])source.Clone();

        var sw = Stopwatch.StartNew();
        BubbleSort(bubble);
        sw.Stop();
        Console.WriteLine($"Bubble: {sw.ElapsedMilliseconds} ms");

        sw.Restart();
        InsertionSort(insertion);
        sw.Stop();
        Console.WriteLine($"Insertion: {sw.ElapsedMilliseconds} ms");

        Console.WriteLine($"Одинаково: {AreEqual(bubble, insertion)}");
    }

    private static int[] CreateRandomArray(int size)
    {
        var rnd = new Random();
        var arr = new int[size];
        for (int i = 0; i < size; i++) arr[i] = rnd.Next(0, 100_000);
        return arr;
    }

    private static void BubbleSort(int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
            for (int j = 0; j < a.Length - 1 - i; j++)
                if (a[j] > a[j + 1])
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
    }

    private static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }

    private static bool AreEqual(int[] a, int[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }
}