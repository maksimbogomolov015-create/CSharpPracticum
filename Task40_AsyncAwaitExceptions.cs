using CSharpPracticum.Common;
using System;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

[TaskInfo(40)]
public sealed class Task40_AsyncAwaitExceptions : ITask
{
    public string Title => "async/await + обработка исключений";
    public string Description => "Асинхронный метод с эмуляцией скачивания.";
    public string[] Requirements => new[]
    {
        "async Task<string> DownloadAsync(string url)",
        "Task.Delay(1000) внутри",
        "Пустой url — ArgumentException",
        "try/catch через await"
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        try
        {
            string ok = await DownloadAsync("https://example.com");
            Console.WriteLine($"Успех: {ok}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            await DownloadAsync("");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
        }
    }

    private static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL не может быть пустым");
        await Task.Delay(1000);
        return $"Данные с {url}";
    }
}
