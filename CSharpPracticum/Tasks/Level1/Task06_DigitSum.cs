using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(6)]
public sealed class Task06_DigitSum : ITask
{
    public string Title => "Сумма цифр числа (строка + арифметика)";
    public string Description => "Найти сумму цифр введённого числа.";
    public string[] Requirements => new[]
    {
        "Способ 1: ToString() и обход символов",
        "Способ 2: while (n > 0) { sum += n % 10; n /= 10; }",
        "Оба способа — отдельными методами",
        "Отрицательные — брать модуль"
    };

    public void Run()
    {
        int[] tests = { 1234, 0, -56 };
        foreach (int n in tests)
            Console.WriteLine($"{n}: string={SumDigitsViaString(n)}, arith={SumDigitsViaArithmetic(n)}");
    }

    private static int SumDigitsViaString(int n)
    {
        n = Math.Abs(n);
        int sum = 0;
        foreach (char ch in n.ToString())
            sum += ch - '0'; 
        return sum;
    }

    private static int SumDigitsViaArithmetic(int n)
    {
        n = Math.Abs(n);
        int sum = 0;
        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }
        return sum;
    }
}