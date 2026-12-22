using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(38)]
public sealed class Task38_ListVsLinkedList : ITask
{
    public string Title => "List<T> vs LinkedList<T> (бенчмарк)";
    public string Description => "Сравнить вставку в середину List и LinkedList.";
    public string[] Requirements => new[]
    {
        "List<int> и LinkedList<int> по 100 000 элементов",
        "Вставить 1000 элементов в середину",
        "Замерить Stopwatch",
        "Объяснить результат в комментарии"
    };

    public void Run()
    {
        const int size = 100_000;
        const int inserts = 1_000;

        var list = new List<int>(size);
        for (int i = 0; i < size; i++) list.Add(i);

        var linked = new LinkedList<int>();
        for (int i = 0; i < size; i++) linked.AddLast(i);

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < inserts; i++)
            list.Insert(list.Count / 2, i);
        sw.Stop();
        long listMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var mid = linked.Find(linked.Count / 2) ?? linked.First!;
        for (int i = 0; i < inserts; i++)
            linked.AddBefore(mid, i);
        sw.Stop();
        long linkedMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"List вставка в середину: {listMs} ms");
        Console.WriteLine($"LinkedList вставка в середину: {linkedMs} ms");
        // Вывод:
        // List<T> хранит элементы в непрерывном массиве: вставка в середину сдвигает O(n) элементов
        // (Array.Copy) — 1000 вставок по ~50 000 сдвигов дают большую нагрузку.
        // LinkedList<T> — двусвязный список: вставка по узлу O(1), но поиск узла O(n).
        // Здесь мы нашли узел один раз (Find середины), поэтому вставка быстрая.
        // Однако у LinkedList плохая локальность памяти и медленный доступ по индексу.
    }
}
