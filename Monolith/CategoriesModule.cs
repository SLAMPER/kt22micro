namespace Monolith
{
    // Модуль 2. Справочник категорий (статьи дохода/расхода).
    internal static class CategoriesModule
    {
        public static string Add(string name, bool isIncome)
        {
            if (name.Length == 0)
                return "Название категории пустое.";

            lock (Store.Lock)
            {
                if (Store.Categories.Any(c => c.Name == name))
                    return $"Категория {name} уже есть.";

                Store.Categories.Add(new Category { Id = Store.NextId(Store.Categories, c => c.Id), Name = name, IsIncome = isIncome });
                return $"Категория {name} добавлена.";
            }
        }

        public static string ListAll()
        {
            lock (Store.Lock)
            {
                if (Store.Categories.Count == 0)
                    return "Категорий нет.";
                return string.Join(", ", Store.Categories.Select(c => $"#{c.Id} {c.Name} ({(c.IsIncome ? "доход" : "расход")})"));
            }
        }
    }
}
