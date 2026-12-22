using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(11)]
public sealed class Task11_MatrixDiagonal : ITask
{
    public string Title => "Диагональ матрицы N×N";
    public string Description => "Найти сумму элементов главной диагонали.";
    public string[] Requirements => new[]
    {
        "N вводится пользователем (>= 2)",
        "Матрица заполняется случайными числами",
        "Сумма без LINQ, в одном цикле for",
        "Вывести матрицу и сумму"
    };

    public void Run()
    {
        int n = ConsoleHelper.ReadInt("Введите N (>=2): ");
        if (n < 2)
        {
            Console.WriteLine("N должно быть >= 2");
            return;
        }

        int[,] matrix = CreateRandomMatrix(n);
        PrintMatrix(matrix);
        Console.WriteLine($"Сумма главной диагонали: {DiagonalSum(matrix)}");
    }

    private static int[,] CreateRandomMatrix(int n)
    {
        var rnd = new Random();
        var m = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                m[i, j] = rnd.Next(1, 10);
        return m;
    }

    private static void PrintMatrix(int[,] m)
    {
        int n = m.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{m[i, j],3}");
            Console.WriteLine();
        }
    }

    private static int DiagonalSum(int[,] m)
    {
        int sum = 0;
        for (int i = 0; i < m.GetLength(0); i++)
            sum += m[i, i];
        return sum;
    }
}