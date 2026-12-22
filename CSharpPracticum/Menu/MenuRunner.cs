using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu
{
    public class MenuRunner
    {
        private readonly List<ITask> _level1Tasks;
        private readonly List<ITask> _level2Tasks;
        private readonly List<ITask> _level3Tasks;

        public MenuRunner()
        {
            _level1Tasks = LoadTasks("CSharpPracticum.Tasks.Level1");
            _level2Tasks = LoadTasks("CSharpPracticum.Tasks.Level2");
            _level3Tasks = LoadTasks("CSharpPracticum.Tasks.Level3");
        }

        private static List<ITask> LoadTasks(string ns)
        {
            return Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(ITask).IsAssignableFrom(t)
                            && !t.IsInterface
                            && !t.IsAbstract
                            && t.Namespace == ns)
                .Select(t => (ITask)Activator.CreateInstance(t)!)
                .OrderBy(t =>
                {
                    var attr = t.GetType().GetCustomAttribute<TaskInfoAttribute>();
                    return attr?.Number ?? int.MaxValue;
                })
                .ToList();
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Практикум по C# ===");
                Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
                Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
                Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
                Console.WriteLine("4. Выход");
                Console.Write("\nВыберите уровень: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RunLevelMenu("Уровень 1: Базовый", _level1Tasks);
                        break;
                    case "2":
                        RunLevelMenu("Уровень 2: Средний", _level2Tasks);
                        break;
                    case "3":
                        RunLevelMenu("Уровень 3: Продвинутый", _level3Tasks);
                        break;
                    case "4":
                    case "0":
                    case "q":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        private void RunLevelMenu(string title, List<ITask> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.Clear();
                Console.WriteLine($"--- {title} ---");
                Console.WriteLine("Пока нет реализованных заданий этого уровня.");
                Pause();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- {title} ---");
                for (int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"{i + 1}. {tasks[i].Title}");
                Console.WriteLine($"{tasks.Count + 1}. Назад");
                Console.Write("\nВыберите задание: ");

                string? input = Console.ReadLine();
                if (int.TryParse(input, out int num))
                {
                    if (num >= 1 && num <= tasks.Count)
                    {
                        RunTask(tasks[num - 1]);
                        continue;
                    }
                    if (num == tasks.Count + 1)
                        return;
                }
                Console.WriteLine("Неверный выбор.");
                Pause();
            }
        }

        private void RunTask(ITask task)
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine(task.Title);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Описание:");
            Console.WriteLine("  " + task.Description);
            Console.WriteLine("\nТребования:");
            foreach (var req in task.Requirements)
                Console.WriteLine("  - " + req);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("[запуск решения...]\n");

            try
            {
                task.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка выполнения: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        private static void Pause()
        {
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}