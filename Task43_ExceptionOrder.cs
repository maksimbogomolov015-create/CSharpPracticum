using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level3;

public class CustomException : Exception
{
    public CustomException(string message) : base(message) { }
}

[TaskInfo(43)]
public sealed class Task43_ExceptionOrder : ITask
{
    public string Title => "Множественные типы исключений, порядок catch";
    public string Description => "Продемонстрировать порядок обработки исключений.";
    public string[] Requirements => new[]
    {
        "FormatException, DivideByZeroException, CustomException",
        "Несколько catch в правильном порядке",
        "Все три сценария",
        "finally с выводом «завершено»",
        "Объяснить в комментарии порядок catch"
    };

    public void Run()
    {
        foreach (string mode in new[] { "format", "divide", "custom" })
        {
            Console.WriteLine($"--- Сценарий: {mode} ---");
            try
            {
                ThrowByMode(mode);
            }
            catch (CustomException ex)
            {
                Console.WriteLine($"CustomException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"DivideByZeroException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("завершено");
            }
        }
        // Порядок catch важен: компилятор требует, чтобы более частные типы
        // ловились раньше общих. Если catch(Exception) поставить первым,
        // остальные блоки станут недостижимыми (ошибка компиляции).
    }

    private static void ThrowByMode(string mode)
    {
        switch (mode)
        {
            case "format": throw new FormatException("Неверный формат");
            case "divide": throw new DivideByZeroException("Деление на ноль");
            case "custom": throw new CustomException("Своя ошибка");
        }
    }
}
