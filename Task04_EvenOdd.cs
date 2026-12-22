using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level1
{
    [TaskInfo(4)]
    public class Task04_EvenOdd : ITask
    {
        public string Title => "Чётность числа (два способа)";
        public string Description => "Определить, чётное ли введённое число.";
        public string[] Requirements => new[]
        {
            "Способ 1: через % 2 == 0",
            "Способ 2: через тернарный оператор ? :",
            "Оба способа — отдельными методами",
            "Вывести оба результата"
        };

        public void Run()
        {
            Console.Write("Введите число: ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine("Некорректное число");
                return;
            }

            Console.WriteLine($"Способ 1 (%): {IsEvenMod(n)}");
            Console.WriteLine($"Способ 2 (?:): {IsEvenTernary(n)}");
        }

        private static bool IsEvenMod(int n) => n % 2 == 0;
        private static bool IsEvenTernary(int n) => (n % 2 == 0) ? true : false;
    }
}