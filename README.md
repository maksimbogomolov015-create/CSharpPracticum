# CSharpPracticum

Практикум по C#: 50 заданий, разбитых на 3 уровня сложности.

## Запуск

```bash
dotnet run --project CSharpPracticum






## Структура

- `CSharpPracticum/Menu/` — меню (`MenuRunner`, `LevelMenu`)
- `CSharpPracticum/Tasks/Level1` — задания 1–15
- `CSharpPracticum/Tasks/Level2` — задания 16–35
- `CSharpPracticum/Tasks/Level3` — задания 36–50
- `CSharpPracticum/Common/` — `ITask`, `TaskInfoAttribute`, `ConsoleHelper`
- `CSharpPracticum.Tests/` — xUnit-тесты (задание 45)

## Таблица заданий

| № | Задание | Статус |
|---|---|---|
| 1–15 | Уровень 1 (базовый) | ✅ |
| 16–35 | Уровень 2 (средний) | ✅ |
| 36–50 | Уровень 3 (продвинутый) | ✅ |

## Заметки по уровням

- **Уровень 1** — база языка, циклы, методы, массивы. Сложности: корректная обработка ввода (`TryParse`), крайние случаи (пустой массив, деление на ноль).
- **Уровень 2** — ООП, интерфейсы, обобщения, паттерны. Сложности: аккуратно выстроить иерархии и контракты (`ITask`, `IShape`).
- **Уровень 3** — async/await, LINQ, производительность, git-сценарии. Сложности: `git rebase -i`, разрешение конфликтов, reflog/bisect.