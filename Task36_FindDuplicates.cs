using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 36. Дубликаты в List (HashSet + GroupBy).</summary>
[TaskInfo(36, 3, "Дубликаты в List (HashSet + GroupBy)")]
public sealed class Task36_FindDuplicates : ITask
{
    public int Number => 36;
    public string Title => "Дубликаты в List (HashSet + GroupBy)";
    public string Description => "Найти дубликаты в списке чисел через HashSet и LINQ GroupBy.";
    public string[] Requirements => new[]
    {
        "Способ 1: HashSet<int>.",
        "Способ 2: GroupBy(x => x).Where(g => g.Count() > 1).",
        "Оба способа оформить отдельными методами."
    };
    public string Hint => "HashSet<int>, Enumerable.GroupBy";

    public void Run()
    {
        var numbers = new List<int> { 1, 2, 3, 2, 4, 5, 1, 6, 3, 3, 7 };
        Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
        Console.WriteLine("HashSet: " + string.Join(", ", FindWithHashSet(numbers)));
        Console.WriteLine("GroupBy: " + string.Join(", ", FindWithGroupBy(numbers)));
    }

    public static List<int> FindWithHashSet(List<int> items)
    {
        var seen = new HashSet<int>();
        var duplicates = new HashSet<int>();
        foreach (int x in items)
        {
            if (seen.Contains(x)) duplicates.Add(x);
            else seen.Add(x);
        }
        return duplicates.OrderBy(x => x).ToList();
    }

    public static List<int> FindWithGroupBy(List<int> items)
    {
        return items.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).OrderBy(x => x).ToList();
    }
}
