namespace Monolith
{
    // Модуль 3. Счета пользователя: кошельки, карты. Хранит баланс.
    internal static class AccountsModule
    {
        public static string Add(int userId, string name)
        {
            lock (Store.Lock)
            {
                if (!Store.Users.Any(u => u.Id == userId))
                    return $"Пользователя #{userId} нет, сначала регистрация (пункт 1).";
                if (name.Length == 0)
                    return "Название счёта пустое.";

                Store.Accounts.Add(new Account { Id = Store.NextId(Store.Accounts, a => a.Id), UserId = userId, Name = name });
                return $"Счёт {name} создан.";
            }
        }

        public static string ListAll()
        {
            lock (Store.Lock)
            {
                if (Store.Accounts.Count == 0)
                    return "Счетов нет.";
                return string.Join(", ", Store.Accounts.Select(a => $"#{a.Id} {a.Name}: {a.Balance} руб."));
            }
        }
    }
}
