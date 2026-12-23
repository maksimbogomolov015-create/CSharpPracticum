# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц
### Запрос
```sql
SELECT * FROM Departments;
SELECT * FROM Employees;
SELECT * FROM Projects;
SELECT * FROM EmployeeProjects;
````

### Результат

Все 4 таблицы созданы с первичными и внешними ключами (включая self-FK `Employees.ManagerId -> Employees.EmployeeId`), запросы `SELECT` выполняются без ошибок.

  

### Вывод

Проверена структура схемы `PracticeDB` и корректность связей между таблицами.

  

## Task 02 — INSERT: заполнение данными

### Запрос

SQL

```sql
SELECT 'Departments' AS TableName, COUNT(*) AS RowsCount FROM Departments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'EmployeeProjects', COUNT(*) FROM EmployeeProjects;
```

### Результат

- `Departments`: 4 строки
    
- `Employees`: 10 строк
    
- `Projects`: 5 строк
    
- `EmployeeProjects`: 14 строк

### Вывод

Тестовые данные успешно загружены пакетами через `INSERT INTO ... VALUES`.

  

## Task 03 — SELECT + WHERE: базовые выборки

### Запрос

SQL

```sql
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeId, EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeId, EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeId, EmployeeName, DepartmentId FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;
```

### Результат

1. Зарплата > 50000: 7 сотрудников.
    
2. Наняты в 2023: Иван Петров, Елена Волкова (2 строки).
    
3. Имя на «А»: Анна Иванова, Алексей Лебедев (2 строки).
    
4. Отдел 2: Ольга Смирнова, Дмитрий Орлов, Елена Волкова (3 строки).
    
5. Зарплата 40000–60000: 6 сотрудников.
### Вывод

Для кириллических строк в `LIKE` важно указывать префикс `N'...'`.

  

## Task 04 — ORDER BY + TOP: сортировка и лимит

### Запрос

SQL

```sql
SELECT TOP (3) EmployeeId, EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP (5) EmployeeId, EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeId, EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;
```

### Результат

- Топ-3 по зарплате: Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000).
    
- Топ-5 по стажу: Алексей Лебедев (2018), Пётр Сидоров (2019), Анна Иванова (2020-03), Ольга Смирнова (2020-09), Мария Кузнецова (2021-11).
    
- Сортировка по отделу (ASC) и зарплате (DESC) выстроена корректно.

### Вывод

`TOP` без `ORDER BY` не гарантирует порядок строк.

  

## Task 05 — Агрегация: COUNT, SUM, AVG, MIN, MAX

### Запрос

SQL

```sql
SELECT
    COUNT(*) AS TotalEmployees,
    SUM(Salary) AS TotalSalary,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary,
    SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS Over50kCount
FROM Employees;
```

### Результат

`TotalEmployees = 10`, `TotalSalary = 589000.00`, `AvgSalary = 58900.00`, `MinSalary = 43000.00`, `MaxSalary = 90000.00`, `Over50kCount = 7`.

  

### Вывод

Агрегатные функции позволяют получить сводку по таблице за один проход.

  

## Task 06 — GROUP BY: статистика по отделам

### Запрос

SQL

```sql
SELECT
    DepartmentId,
    COUNT(*) AS EmployeesCount,
    ROUND(AVG(Salary), 2) AS AvgSalary,
    SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;
```

### Результат

- Отдел 4: 1 сотр., avg 90000.00, sum 90000.00
    
- Отдел 1: 4 сотр., avg 60000.00, sum 240000.00
    
- Отдел 2: 3 сотр., avg 57000.00, sum 171000.00
    
- Отдел 3: 2 сотр., avg 44000.00, sum 88000.00

### Вывод

Сортировка по алиасу агрегата `AvgSalary` работает в `ORDER BY`.

  

## Task 07 — GROUP BY + HAVING: фильтрация групп

### Запрос

SQL

```sql
SELECT DepartmentId, COUNT(*) AS EmployeesCount FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, ROUND(AVG(Salary), 2) AS AvgSalary FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS TotalSalary FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
```

### Результат

- `COUNT(*) > 2`: отделы 1, 2.
    
- `AVG(Salary) > 55000`: отделы 4, 1, 2.
    
- `SUM(Salary) > 150000`: отделы 1, 2.

### Вывод

`WHERE` фильтрует строки до группировки, `HAVING` — уже сформированные группы.

  

## Task 08 — INNER JOIN: сотрудники и отделы

### Запрос

SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;
```

### Результат

Выведено 10 строк с названием отдела, именем сотрудника и зарплатой, отсортировано по отделу и убыванию зарплаты.

  

### Вывод

`INNER JOIN` соединяет только совпадающие ключи в обеих таблицах.

  

## Task 09 — LEFT JOIN: сотрудники без проектов

### Запрос

SQL

```sql
SELECT e.EmployeeId, e.EmployeeName
FROM Employees AS e
LEFT JOIN EmployeeProjects AS ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;
```

### Результат

1 строка: `EmployeeId = 9`, `Наталья Соколова`.

  

### Вывод

Паттерн `LEFT JOIN ... WHERE right.key IS NULL` надёжно находит записи без связей.

  

## Task 10 — Множественный JOIN: сотрудники, отделы, проекты

### Запрос

SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects AS ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects AS p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName ASC, e.EmployeeName ASC, p.ProjectName ASC;
```

### Результат

Выведено 14 строк назначений со всеми 4 атрибутами (сотрудник, отдел, проект, часы).

  

### Вывод

При цепочке `INNER JOIN` сотрудники без проектов в выборку не попадают.

  

## Task 11 — Self-join: иерархия руководителей

### Запрос

SQL

```sql
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees AS e
LEFT JOIN Employees AS m ON e.ManagerId = m.EmployeeId;
```

### Результат

10 строк: для сотрудников с `ManagerId` выведено имя руководителя (Иван → Анна, Мария → Пётр, Дмитрий → Ольга, Наталья → Алексей), для остальных — `NULL`.

  

### Вывод

Для сохранения сотрудников без руководителя нужен `LEFT JOIN`, а не `INNER JOIN`.

  

## Task 12 — Подзапросы в WHERE

### Запрос

SQL

```sql
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary > (SELECT AVG(Salary) FROM Employees);
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```

### Результат

- Выше средней (58900): Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000), Ольга Смирнова (61000).
    
- Максимальная: Алексей Лебедев (90000).

### Вывод

Скалярный подзапрос в `WHERE` заменяет жёстко заданное число.

  

## Task 13 — Скалярные подзапросы в SELECT

### Запрос

SQL

```sql
SELECT
    e.EmployeeName,
    e.Salary,
    e.DepartmentId,
    ROUND(e.Salary - (SELECT AVG(e2.Salary) FROM Employees AS e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS DiffFromDeptAvg
FROM Employees AS e;
```

### Результат

Для каждого сотрудника выведено отклонение его зарплаты от средней по своему отделу (например, Анна Иванова: `+5000.00`, Алексей Лебедев: `0.00`).

  

### Вывод

Коррелированный подзапрос выполняется с привязкой к `e.DepartmentId` текущей строки.

  

## Task 14 — EXISTS / NOT EXISTS

### Запрос

SQL

```sql
SELECT e.EmployeeId, e.EmployeeName FROM Employees AS e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects AS ep WHERE ep.EmployeeId = e.EmployeeId);

SELECT e.EmployeeId, e.EmployeeName FROM Employees AS e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects AS ep WHERE ep.EmployeeId = e.EmployeeId);
```

### Результат

- `EXISTS`: 9 сотрудников (все, кроме Натальи Соколовой).
    
- `NOT EXISTS`: 1 сотрудник (`Наталья Соколова`).

### Вывод

`EXISTS` часто удобнее `JOIN`, когда нужно проверить только факт наличия связанной записи без дублирования строк.

  

## Task 15 — UNION / UNION ALL

### Запрос

SQL

```sql
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE HireDate < '2022-01-01';

SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE HireDate < '2022-01-01';
```

### Результат

- `UNION`: 6 уникальных строк.
    
- `UNION ALL`: 10 строк (4 пересекающихся сотрудника продублированы).

### Вывод

`UNION` тратит ресурсы на удаление дубликатов; если уникальность не нужна, быстрее `UNION ALL`.

  

## Task 16 — UPDATE: изменение данных

### Запрос

SQL

```sql
SELECT EmployeeId, EmployeeName, DepartmentId, HireDate, Salary FROM Employees WHERE DepartmentId = 1 OR HireDate < '2022-01-01' OR EmployeeId = 7;
UPDATE Employees SET Salary = ROUND(Salary * 1.10, 2) WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
UPDATE Employees SET HireDate = '2023-07-01' WHERE EmployeeId = 7;
SELECT EmployeeId, EmployeeName, DepartmentId, HireDate, Salary FROM Employees WHERE DepartmentId = 1 OR HireDate < '2022-01-01' OR EmployeeId = 7;
```

### Результат

Зарплаты отдела 1 увеличены на 10%, сотрудникам с датой найма до 2022 года добавлено 5000, у `EmployeeId = 7` обновлена `HireDate`.

  

### Вывод

Проверка через `SELECT` до и после `UPDATE` снижает риск ошибочного массового обновления.

  

## Task 17 — DELETE: удаление данных

### Запрос

SQL

```sql
DELETE FROM EmployeeProjects WHERE Hours = 0;
DELETE FROM EmployeeProjects WHERE EmployeeId = 9;
UPDATE Employees SET ManagerId = NULL WHERE ManagerId = 9;
DELETE FROM Employees WHERE EmployeeId = 9;
```

### Результат

`Hours = 0`: удалено 0 строк. Сотрудник `EmployeeId = 9` удалён без нарушения FK. На временной копии `#EmployeesCopy` проверены `DELETE` с `WHERE` и без.

  

### Вывод

При удалении записи с внешними ключами нужно сначала очистить или обнулить дочерние ссылки.

  

## Task 18 — Транзакции: BEGIN TRAN / COMMIT / ROLLBACK

### Запрос

SQL

```sql
BEGIN TRANSACTION;
    UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
    SELECT EmployeeId, Salary AS InsideRollbackTran FROM Employees WHERE EmployeeId = 1;
ROLLBACK TRANSACTION;
SELECT EmployeeId, Salary AS AfterRollback FROM Employees WHERE EmployeeId = 1;

BEGIN TRANSACTION;
    UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
    SELECT EmployeeId, Salary AS InsideCommitTran FROM Employees WHERE EmployeeId = 1;
COMMIT TRANSACTION;
SELECT EmployeeId, Salary AS AfterCommit FROM Employees WHERE EmployeeId = 1;
```

### Результат

После `ROLLBACK` зарплата вернулась к исходному значению; после `COMMIT` увеличение на 1000 сохранилось.

  

### Вывод

Транзакции позволяют безопасно тестировать и отменять изменения данных.

  

## Task 19 — Представления (VIEW)

### Запрос

SQL

```sql
CREATE VIEW dbo.vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects AS ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects AS p ON ep.ProjectId = p.ProjectId;
GO
SELECT * FROM dbo.vw_EmployeeDetails;
GO
DROP VIEW dbo.vw_EmployeeDetails;
```

### Результат

`SELECT * FROM dbo.vw_EmployeeDetails` вернул таблицу назначений; `DROP VIEW` выполнен без ошибок.

  

### Вывод

Представление инкапсулирует сложный `JOIN` для повторного использования.

  

## Task 20 — Индексы: создание и анализ

### Запрос

SQL

```sql
SET STATISTICS IO ON;
SELECT EmployeeId, EmployeeName, DepartmentId, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
CREATE NONCLUSTERED INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE NONCLUSTERED INDEX IX_Employees_Salary ON Employees(Salary);
SELECT EmployeeId, EmployeeName, DepartmentId, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
SET STATISTICS IO OFF;
```

### Результат

Индексы созданы. На маленькой таблице (10 строк) оптимизатор может предпочесть Clustered Index Scan, на больших объёмах — Index Seek с меньшим числом `logical reads`.

  

### Вывод

Статистика `SET STATISTICS IO ON` и актуальный план (`Ctrl+M` в SSMS) показывают реальную пользу индекса.

  

## Task 21 — Хранимые процедуры

### Запрос

SQL

```sql
EXEC dbo.sp_GetEmployeesByDepartment @DeptId = 1;

DECLARE @AvgOut DECIMAL(10,2);
EXEC dbo.sp_GetDepartmentAvgSalary @DeptId = 1, @AvgSalary = @AvgOut OUTPUT;
SELECT @AvgOut AS Dept1AvgSalary;
```

### Результат

Первая процедура вернула список сотрудников отдела 1; вторая через `OUTPUT`-параметр вернула среднюю зарплату отдела.

  

### Вывод

`OUTPUT`-параметры удобны для возврата скалярных значений из процедуры.

  

## Task 22 — Функции: скалярная и табличная

### Запрос

SQL

```sql
SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;
SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(50000, 75000);
```

### Результат

Скалярная функция рассчитала годовую зарплату (`Salary * 12`) для каждой строки; табличная функция вернула сотрудников в заданном диапазоне.

  

### Вывод

Скалярные функции вызываются в `SELECT`, табличные — в `FROM`.

  

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK

### Запрос

SQL

```sql
SELECT
    EmployeeName, DepartmentId, Salary,
    ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum,
    RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptRank,
    DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptDenseRank
FROM Employees;
```

### Результат

Выведены глобальный номер строки (`ROW_NUMBER`) и ранги внутри каждого отдела (`RANK` и `DENSE_RANK`).

  

### Вывод

При равных значениях `RANK` оставляет пропуски в нумерации, а `DENSE_RANK` — нет.

  

## Task 24 — Оконные агрегаты: SUM OVER, AVG OVER

### Запрос

SQL

```sql
SELECT
    EmployeeName, DepartmentId, Salary,
    SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotalSalary,
    ROUND(AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DeptAvgSalary,
    ROUND(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DiffFromDeptAvg
FROM Employees;
```

### Результат

Оконные суммы и средние совпали с результатами `GROUP BY` из задания 6, отклонение выведено без схлопывания строк.

  

### Вывод

Оконные функции сохраняют детальную строку и добавляют агрегаты рядом.

  

## Task 25 — CTE (Common Table Expressions)

### Запрос

SQL

```sql
WITH AvgSalary AS (SELECT AVG(Salary) AS AvgSal FROM Employees)
SELECT e.EmployeeId, e.EmployeeName, e.Salary
FROM Employees AS e CROSS JOIN AvgSalary AS a
WHERE e.Salary > a.AvgSal;
```

### Результат

Результат полностью совпал с заданием 12; дополнительно выведен топ-3 отделов по средней зарплате.

  

### Вывод

CTE читаются последовательно сверху вниз и упрощают поддержку сложных запросов по сравнению с вложенными подзапросами.

  

## Task 26 — CASE: условная логика в SELECT

### Запрос

SQL

```sql
SELECT
    EmployeeName, Salary,
    CASE WHEN Salary > 60000 THEN N'High' WHEN Salary BETWEEN 40000 AND 60000 THEN N'Medium' ELSE N'Low' END AS SalaryLevel,
    HireDate,
    CASE WHEN HireDate < '2020-01-01' THEN N'Senior' WHEN HireDate < '2023-01-01' THEN N'Mid' ELSE N'Junior' END AS Tenure
FROM Employees;
```

### Результат

Каждому сотруднику назначены категории `SalaryLevel` и `Tenure`, `NULL`-значений нет.

  

### Вывод

Ветка `ELSE` в `CASE` защищает от непредусмотренных `NULL`.

  

## Task 27 — Работа с датами: DATEADD, DATEDIFF, FORMAT

### Запрос

SQL

```sql
SELECT
    EmployeeName, HireDate,
    DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsOfService,
    DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsOfService,
    DATEADD(YEAR, 1, HireDate) AS OneYearAfterHire,
    FORMAT(HireDate, 'dd.MM.yyyy') AS FormattedHireDate
FROM Employees;
```

### Результат

Выведены стаж в годах и месяцах, дата годовщины найма и отформатированная дата в формате `dd.MM.yyyy`.

  

### Вывод

`FORMAT` удобен для вывода, но для фильтрации и сортировки лучше работать с нативным типом `DATE`.

```

Можешь целиком заменить содержимое `database/sql-notes.md` этим текстом.
```