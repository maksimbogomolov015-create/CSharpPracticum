using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(36)]
public sealed class Task36_ListDuplicates : ITask
{
    public string Title => "Дубликаты в List (HashSet + GroupBy)";
    public string Description => "Найти дубликаты в списке чисел двумя способами.";
    public string[] Requirements => new[]
    {
        "HashSet<int> + Contains",
        "LINQ GroupBy + Where(Count > 1)",
        "Оба метода отдельно",
        "Продемонстрировать на списке с повторами"
    };

    public void Run()
    {
        var numbers = new List<int> { 1, 2, 3, 2, 4, 5, 3, 6, 1 };
        Console.WriteLine($"Список: {string.Join(", ", numbers)}");
        Console.WriteLine($"HashSet: {string.Join(", ", FindDuplicatesHashSet(numbers))}");
        Console.WriteLine($"LINQ:    {string.Join(", ", FindDuplicatesLinq(numbers))}");
    }

    private static List<int> FindDuplicatesHashSet(List<int> numbers)
    {
        var seen = new HashSet<int>();
        var duplicates = new List<int>();
        foreach (int n in numbers)
        {
            if (!seen.Add(n) && !duplicates.Contains(n))
                duplicates.Add(n);
        }
        return duplicates;
    }

    private static List<int> FindDuplicatesLinq(List<int> numbers)
        => numbers.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
}
