using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level1
{
    [TaskInfo(2)]
    public class Task02_Primitives : ITask
    {
        public string Title => "Переменные примитивных типов";
        public string Description => "Объявить переменные примитивных типов и вывести значения и типы.";
        public string[] Requirements => new[]
        {
            "Минимум: int, long, double, float, decimal, bool, char, string",
            "Для каждой — значение и GetType().Name",
            "decimal с суффиксом m, float с f"
        };

        public void Run()
        {
            int i = 42;
            long l = 1234567890123L;
            double d = 3.14;
            float f = 2.5f;
            decimal m = 10.5m;
            bool b = true;
            char c = 'A';
            string s = "Привет";

            Console.WriteLine($"i = {i} ({i.GetType().Name})");
            Console.WriteLine($"l = {l} ({l.GetType().Name})");
            Console.WriteLine($"d = {d} ({d.GetType().Name})");
            Console.WriteLine($"f = {f} ({f.GetType().Name})");
            Console.WriteLine($"m = {m} ({m.GetType().Name})");
            Console.WriteLine($"b = {b} ({b.GetType().Name})");
            Console.WriteLine($"c = {c} ({c.GetType().Name})");
            Console.WriteLine($"s = {s} ({s.GetType().Name})");
        }
    }
}