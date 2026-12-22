using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level1
{
    [TaskInfo(3)]
    public class Task03_Calculator : ITask
    {
        public string Title => "Калькулятор с обработкой деления на ноль";
        public string Description => "Принимает два числа и оператор, выводит результат.";
        public string[] Requirements => new[]
        {
            "Оператор через switch",
            "Деление на ноль — сообщение, не падать",
            "Некорректный оператор — «Неизвестная операция»",
            "Ввод через double.TryParse"
        };

        public void Run()
        {
            Console.Write("Введите первое число: ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Некорректное число");
                return;
            }

            Console.Write("Введите оператор (+ - * /): ");
            string op = Console.ReadLine() ?? "";

            Console.Write("Введите второе число: ");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Некорректное число");
                return;
            }

            switch (op)
            {
                case "+": Console.WriteLine($"{a} + {b} = {a + b}"); break;
                case "-": Console.WriteLine($"{a} - {b} = {a - b}"); break;
                case "*": Console.WriteLine($"{a} * {b} = {a * b}"); break;
                case "/":
                    if (b == 0) Console.WriteLine("Ошибка: деление на ноль");
                    else Console.WriteLine($"{a} / {b} = {a / b}");
                    break;
                default:
                    Console.WriteLine("Неизвестный запрос");
                    break;
            }
        }
    }
}