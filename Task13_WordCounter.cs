using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(13)]
public sealed class Task13_WordCounter : ITask
{
    public string Title => "Счётчик вхождений слов (Dictionary)";
    public string Description => "Посчитать, сколько раз каждое слово встречается в тексте.";
    public string[] Requirements => new[]
    {
        "Dictionary<string, int>",
        "Разбить по пробелам и пунктуации",
        "Нижний регистр",
        "Сортировка по убыванию количества"
    };

    public void Run()
    {
        string text = "Привет мир! Привет, мир. Мир и привет!";
        var counts = CountWords(text);

        foreach (var (word, count) in SortByCountDescending(counts))
            Console.WriteLine($"{word} → {count}");
    }

    private static Dictionary<string, int> CountWords(string text)
    {
        var counts = new Dictionary<string, int>();
        char[] separators = { ' ', '.', ',', '!', '?', ';', ':', '-', '\n', '\r', '\t' };

        foreach (string word in text.Split(separators, StringSplitOptions.RemoveEmptyEntries))
        {
            string key = word.ToLowerInvariant();
            counts[key] = counts.TryGetValue(key, out int c) ? c + 1 : 1;
        }

        return counts;
    }

    private static IEnumerable<(string Word, int Count)> SortByCountDescending(Dictionary<string, int> counts)
    {
        // Без LINQ
        var list = new List<KeyValuePair<string, int>>(counts);
        list.Sort((a, b) => b.Value.CompareTo(a.Value));
        foreach (var kv in list)
            yield return (kv.Key, kv.Value);
    }
}