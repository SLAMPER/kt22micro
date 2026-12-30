namespace Monolith
{
    // Модуль 6. Отчёты: сводка за текущий месяц. Считает по данным всех предыдущих модулей.
    internal static class ReportsModule
    {
        public static string MonthReport()
        {
            lock (Store.Lock)
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                var ops = Store.Operations
                    .Where(o => o.Date.Year == today.Year && o.Date.Month == today.Month)
                    .ToList();

                if (ops.Count == 0)
                    return "За этот месяц операций нет.";

                decimal income = ops.Where(o => o.IsIncome).Sum(o => o.Amount);
                decimal expense = ops.Where(o => !o.IsIncome).Sum(o => o.Amount);

                var top = ops.Where(o => !o.IsIncome)
                    .GroupBy(o => GetCategoryName(o.CategoryId))
                    .Select(g => new { Name = g.Key, Sum = g.Sum(o => o.Amount) })
                    .OrderByDescending(x => x.Sum)
                    .Take(3);

                return $"Отчёт за {today:MM.yyyy}\n" +
                       $"Доходы: {income} руб.\n" +
                       $"Расходы: {expense} руб.\n" +
                       $"Баланс месяца: {income - expense} руб.\n" +
                       $"Топ расходов: {string.Join(", ", top.Select(t => $"{t.Name} {t.Sum} руб."))}";
            }
        }

        private static string GetCategoryName(int id)
        {
            return Store.Categories.FirstOrDefault(c => c.Id == id)?.Name ?? "?";
        }
    }
}
