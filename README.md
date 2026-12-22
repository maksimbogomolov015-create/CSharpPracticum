# Практикум по C# (50 заданий)

Консольное приложение .NET 8 с единой точкой входа и многоуровневым меню для запуска всех 50 заданий практикума.
---
КАК ЗАПУСТИТЬ

dotnet run --project CSharpPracticum

---

```text
CSharpPracticum/
├─ CSharpPracticum.slnx
├─ .gitignore
├─ .editorconfig
└─ CSharpPracticum/
   ├─ CSharpPracticum.csproj
   ├─ Program.cs
   ├─ Common/
   │  ├─ ConsoleHelper.cs
   │  ├─ ITask.cs
   │  └─ TaskInfoAttribute.cs
   ├─ Menu/
   │  ├─ LevelMenu.cs
   │  └─ MenuRunner.cs
   └─ Tasks/
      ├─ Level1/              // Task01..Task15
      ├─ Level2/              // Task16..Task35
      └─ Level3/              // Task36..Task50
```
````[cite: 2]

## Статус заданий

| № | Уровень | Название | Статус |
|---|---------|----------|--------|
| 1–15 | Уровень 1 — Базовый | Основы C#, циклы, массивы, строки, Dictionary, DateTime, Git | выполнено |
| 16–35 | Уровень 2 — Средний | Расширения, ООП, паттерны, коллекции, исключения, LINQ, Git | выполнено |
| 36–50 | Уровень 3 — Продвинутый | HashSet, мемоизация, async/await, Todo JSON, Библиотека, Git | выполнено |

## Краткие заметки по уровням

- **Уровень 1 (1–15):** отработаны базовый синтаксис, безопасный ввод (`TryParse`), алгоритмы без LINQ и базовый сценарий Git (ветки, merge, конфликт).
- **Уровень 2 (16–35):** реализованы extension-методы, собственные стек/очередь, обобщения, иерархии ООП, паттерны Стратегия и Фабрика, LINQ-запросы и `.editorconfig`/`.gitignore`.
- **Уровень 3 (36–50):** реализованы бенчмарки коллекций и мемоизации, `yield return`, `async/await` + `Task.WhenAll` + `CancellationToken`, порядок `catch`, мини-проекты Todo List (JSON) и Библиотека с проверками, а также продвинутые команды Git.
