using CSharpPracticum.Common;
using System.Globalization;

namespace CSharpPracticum.Tasks.Level1;

[TaskInfo(14)]
public sealed class Task14_AgeCalculator : ITask
{
    public string Title => "Возраст по дате рождения";
    public string Description => "Вычислить точный возраст в годах, месяцах и днях.";
    public string[] Requirements => new[]
    {
        "Ввод через DateTime.TryParse/TryParseExact",
        "Учесть, что день рождения в этом году мог ещё не наступить",
        "Вывести «X лет, Y месяцев, Z дней»",
        "Некорректная дата — сообщение, не падать"
    };

    public void Run()
    {
        string input = ConsoleHelper.ReadString("Введите дату рождения (dd.MM.yyyy): ");
        if (!DateTime.TryParseExact(input, "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birth))
        {
            Console.WriteLine("Некорректная дата");
            return;
        }

        DateTime today = DateTime.Today;
        if (birth > today)
        {
            Console.WriteLine("Дата рождения в будущем");
            return;
        }

        var (years, months, days) = CalculateAge(birth, today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }

    private static (int Years, int Months, int Days) CalculateAge(DateTime birth, DateTime today)
    {
        int years = today.Year - birth.Year;
        int months = today.Month - birth.Month;
        int days = today.Day - birth.Day;

        if (days < 0)
        {
            months--;
            DateTime prevMonth = today.AddMonths(-1);
            days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return (years, months, days);
    }
}