using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace PracticeDbTasks
{
    internal class Program
    {
        private static async Task Main()
        {
            string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Переменная окружения PRACTICE_DB_CONNECTION не задана.");
                return;
            }

            Console.WriteLine("=== Практикум БД: Задания 28–30 ===");
            Console.WriteLine("1. Задание 28 — SELECT сотрудников");
            Console.WriteLine("2. Задание 29 — параметризованный INSERT");
            Console.WriteLine("3. Задание 30 — отчёт по отделам");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await RunTask28Async(connectionString);
                    break;
                case "2":
                    Console.Write("Имя сотрудника: ");
                    string name = Console.ReadLine() ?? string.Empty;
                    Console.Write("Зарплата: ");
                    decimal.TryParse(Console.ReadLine(), out decimal salary);
                    Console.Write("DepartmentId: ");
                    int.TryParse(Console.ReadLine(), out int deptId);
                    await AddEmployeeAsync(connectionString, name, salary, deptId);
                    break;
                case "3":
                    await RunTask30ReportAsync(connectionString);
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }

        // Задание 28: подключение и SELECT
        private static async Task RunTask28Async(string connectionString)
        {
            const string sql = "SELECT EmployeeName, Salary FROM Employees;";
            try
            {
                await using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                await using var cmd = new SqlCommand(sql, conn);
                await using var reader = await cmd.ExecuteReaderAsync();

                Console.WriteLine("\nСотрудники:");
                while (await reader.ReadAsync())
                {
                    string empName = reader.GetString(0);
                    decimal empSalary = reader.GetDecimal(1);
                    Console.WriteLine($"- {empName}: {empSalary:N2}");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка SQL ({ex.Number}): {ex.Message}");
            }
        }

        // Задание 29: параметризованный INSERT
        private static async Task AddEmployeeAsync(string connectionString, string name, decimal salary, int departmentId)
        {
            const string insertSql = @"
                INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId)
                VALUES (@name, @salary, CAST(GETDATE() AS DATE), @deptId, NULL);";

            const string selectSql = @"
                SELECT TOP (1) EmployeeId, EmployeeName, Salary, DepartmentId
                FROM Employees
                WHERE EmployeeName = @name AND Salary = @salary AND DepartmentId = @deptId
                ORDER BY EmployeeId DESC;";

            try
            {
                await using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                await using (var insertCmd = new SqlCommand(insertSql, conn))
                {
                    insertCmd.Parameters.AddWithValue("@name", name);
                    insertCmd.Parameters.AddWithValue("@salary", salary);
                    insertCmd.Parameters.AddWithValue("@deptId", departmentId);

                    int affected = await insertCmd.ExecuteNonQueryAsync();
                    Console.WriteLine($"Добавлено строк: {affected}");
                }

                await using (var selectCmd = new SqlCommand(selectSql, conn))
                {
                    selectCmd.Parameters.AddWithValue("@name", name);
                    selectCmd.Parameters.AddWithValue("@salary", salary);
                    selectCmd.Parameters.AddWithValue("@deptId", departmentId);

                    await using var reader = await selectCmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        Console.WriteLine($"Подтверждение: ID={reader.GetInt32(0)}, {reader.GetString(1)}, {reader.GetDecimal(2):N2}, DeptId={reader.GetInt32(3)}");
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка SQL ({ex.Number}): {ex.Message}");
            }
        }

        // Задание 30: мини-отчёт по отделам
        private static async Task RunTask30ReportAsync(string connectionString)
        {
            const string sql = @"
                SELECT
                    d.DepartmentName,
                    COUNT(e.EmployeeId) AS EmpCount,
                    AVG(e.Salary) AS AvgSalary
                FROM Departments d
                LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
                GROUP BY d.DepartmentName;";

            try
            {
                await using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                await using var cmd = new SqlCommand(sql, conn);
                await using var reader = await cmd.ExecuteReaderAsync();

                if (!reader.HasRows)
                {
                    Console.WriteLine("Данные отсутствуют.");
                    return;
                }

                Console.WriteLine();
                Console.WriteLine($"{"Отдел",-20} | {"Сотр.",-6} | {"Средняя з/п",12}");
                Console.WriteLine(new string('-', 44));

                while (await reader.ReadAsync())
                {
                    string deptName = reader.GetString(0);
                    int empCount = reader.GetInt32(1);
                    string avgSalaryStr = reader.IsDBNull(2) ? "N/A" : reader.GetDecimal(2).ToString("N2");
                    Console.WriteLine($"{deptName,-20} | {empCount,-6} | {avgSalaryStr,12}");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка SQL ({ex.Number}): {ex.Message}");
            }
        }
    }
}
