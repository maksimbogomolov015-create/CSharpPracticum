using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CSharpPracticum.Tasks.Level3;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

public class TaskRepository
{
    private readonly string _path;
    public List<TaskItem> Items { get; private set; } = new();

    public TaskRepository(string path)
    {
        _path = path;
        Load();
    }

    public void Load()
    {
        if (!File.Exists(_path)) { Items = new List<TaskItem>(); return; }
        try
        {
            var json = File.ReadAllText(_path);
            Items = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
        catch { Items = new List<TaskItem>(); }
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(Items, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_path, json);
    }
}

[TaskInfo(44)]
public sealed class Task44_TodoListJson : ITask
{
    public string Title => "Мини-проект Todo List (классы + JSON)";
    public string Description => "Консольное приложение для списка задач с сохранением в JSON.";
    public string[] Requirements => new[]
    {
        "TaskItem (Id, Title, IsDone), TaskRepository (CRUD), TaskService",
        "CRUD: добавить, вывести, отметить, удалить",
        "Сохранение/загрузка System.Text.Json (tasks.json)",
        "Меню с выбором действий",
        "Обработка ошибок"
    };

    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "tasks.json");
        var repo = new TaskRepository(path);
        int nextId = repo.Items.Count == 0 ? 1 : repo.Items.Max(x => x.Id) + 1;

        while (true)
        {
            Console.WriteLine("\n1. Добавить\n2. Показать все\n3. Отметить выполненной\n4. Удалить\n0. Выход");
            Console.Write("Выбор: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Название: ");
                    string title = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(title)) { Console.WriteLine("Пустое название"); break; }
                    repo.Items.Add(new TaskItem { Id = nextId++, Title = title });
                    repo.Save();
                    Console.WriteLine("Добавлено.");
                    break;
                case "2":
                    if (repo.Items.Count == 0) Console.WriteLine("Список пуст.");
                    foreach (var t in repo.Items)
                        Console.WriteLine($"{t.Id}. [{(t.IsDone ? "x" : " ")}] {t.Title}");
                    break;
                case "3":
                    Console.Write("Id: ");
                    if (int.TryParse(Console.ReadLine(), out int idDone))
                    {
                        var item = repo.Items.FirstOrDefault(x => x.Id == idDone);
                        if (item is null) Console.WriteLine("Не найдено");
                        else { item.IsDone = true; repo.Save(); Console.WriteLine("Отмечено."); }
                    }
                    break;
                case "4":
                    Console.Write("Id: ");
                    if (int.TryParse(Console.ReadLine(), out int idDel))
                    {
                        var item = repo.Items.FirstOrDefault(x => x.Id == idDel);
                        if (item is null) Console.WriteLine("Не найдено");
                        else { repo.Items.Remove(item); repo.Save(); Console.WriteLine("Удалено."); }
                    }
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
        }
    }
}
