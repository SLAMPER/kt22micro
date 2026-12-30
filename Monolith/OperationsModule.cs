namespace Monolith
{
    // Модуль 4. Операции: приход/расход по счёту и категории. Здесь видна связность
    // монолита: одна операция меняет баланс счёта (модуль 3), сверяется с категорией
    // (модуль 2) и учитывается в лимите (модуль 5).
    internal static class OperationsModule
    {
        public static string Add(int accountId, int categoryId, decimal amount, string comment)
        {
            if (amount <= 0)
                return "Сумма должна быть больше нуля.";

            lock (Store.Lock)
            {
                Account? account = Store.Accounts.FirstOrDefault(a => a.Id == accountId);
                Category? category = Store.Categories.FirstOrDefault(c => c.Id == categoryId);

                if (account == null)
                    return $"Счёта #{accountId} нет.";
                if (category == null)
                    return $"Категории #{categoryId} нет.";

                Store.Operations.Add(new Operation
                {
                    Id = Store.NextId(Store.Operations, o => o.Id),
                    AccountId = accountId,
                    CategoryId = categoryId,
                    Amount = amount,
                    IsIncome = category.IsIncome,
                    Date = DateOnly.FromDateTime(DateTime.Today),
                    Comment = comment
                });

                account.Balance += category.IsIncome ? amount : -amount;

                Budget? budget = Store.Budgets.FirstOrDefault(b => b.CategoryId == categoryId
                    && b.Year == DateTime.Today.Year && b.Month == DateTime.Today.Month);
                string warning = "";
                if (budget != null && !category.IsIncome)
                {
                    decimal spent = SpentThisMonth(categoryId);
                    if (spent > budget.Limit)
                        warning = $" Внимание: лимит {budget.Limit} руб. превышен (расход {spent} руб.).";
                }

                return $"Операция #{amount} по {category.Name} проведена.{warning}";
            }
        }

        public static string ListAll()
        {
            lock (Store.Lock)
            {
                if (Store.Operations.Count == 0)
                    return "Операций нет.";
                return string.Join("\n", Store.Operations.Select(o =>
                    $"#{o.Id} {o.Date:dd.MM.yyyy} {(o.IsIncome ? "+" : "-")}{o.Amount} " +
                    $"(счёт {o.AccountId}, категория {GetCategoryName(o.CategoryId)}) {o.Comment}"));
            }
        }

        public static decimal SpentThisMonth(int categoryId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            return Store.Operations
                .Where(o => o.CategoryId == categoryId && !o.IsIncome
                    && o.Date.Year == today.Year && o.Date.Month == today.Month)
                .Sum(o => o.Amount);
        }

        private static string GetCategoryName(int id)
        {
            return Store.Categories.FirstOrDefault(c => c.Id == id)?.Name ?? "?";
        }
    }
}
