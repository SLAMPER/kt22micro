namespace Monolith
{
    // Модуль 5. Лимиты расходов по категории на месяц.
    internal static class BudgetsModule
    {
        public static string Set(int categoryId, decimal limit)
        {
            if (limit <= 0)
                return "Лимит должен быть больше нуля.";

            lock (Store.Lock)
            {
                Category? category = Store.Categories.FirstOrDefault(c => c.Id == categoryId);
                if (category == null)
                    return $"Категории #{categoryId} нет.";

                Budget? budget = Store.Budgets.FirstOrDefault(b => b.CategoryId == categoryId
                    && b.Year == DateTime.Today.Year && b.Month == DateTime.Today.Month);
                if (budget == null)
                {
                    budget = new Budget
                    {
                        Id = Store.NextId(Store.Budgets, b => b.Id),
                        CategoryId = categoryId,
                        Year = DateTime.Today.Year,
                        Month = DateTime.Today.Month,
                        Limit = limit
                    };
                    Store.Budgets.Add(budget);
                }
                else
                {
                    budget.Limit = limit;
                }

                return $"Лимит по категории {category.Name}: {limit} руб./мес.";
            }
        }

        public static string Status()
        {
            lock (Store.Lock)
            {
                if (Store.Budgets.Count == 0)
                    return "Лимитов не задано.";

                var lines = Store.Budgets.Select(b =>
                {
                    decimal spent = OperationsModule.SpentThisMonth(b.CategoryId);
                    string name = Store.Categories.FirstOrDefault(c => c.Id == b.CategoryId)?.Name ?? "?";
                    return $"{name}: {spent}/{b.Limit} руб.{(spent > b.Limit ? " ПРЕВЫШЕН" : "")}";
                });
                return string.Join("\n", lines);
            }
        }
    }
}
