namespace Monolith
{
    // Общее in-memory хранилище монолита. Все модули работают с одними и теми же
    // списками напрямую и видят чужие данные без запроса — именно эта связность
    // станет главной причиной проблем при росте приложения (см. план декомпозиции в README.md).
    internal static class Store
    {
        public static readonly object Lock = new();

        public static readonly List<User> Users = new();
        public static readonly List<Category> Categories = new();
        public static readonly List<Account> Accounts = new();
        public static readonly List<Operation> Operations = new();
        public static readonly List<Budget> Budgets = new();

        public static int NextId<T>(List<T> list, Func<T, int> getId)
        {
            return list.Count == 0 ? 1 : list.Max(getId) + 1;
        }
    }
}
