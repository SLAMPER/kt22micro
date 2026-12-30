namespace Monolith
{
    // Модуль 1. Пользователи: учётные записи.
    internal static class UsersModule
    {
        public static string Register(string login, string password)
        {
            if (login.Length == 0 || password.Length == 0)
                return "Логин и пароль не могут быть пустыми.";

            lock (Store.Lock)
            {
                if (Store.Users.Any(u => u.Login == login))
                    return $"Логин {login} уже занят.";

                Store.Users.Add(new User { Id = Store.NextId(Store.Users, u => u.Id), Login = login, Password = password });
                return $"Пользователь {login} зарегистрирован.";
            }
        }

        public static string ListUsers()
        {
            lock (Store.Lock)
            {
                if (Store.Users.Count == 0)
                    return "Пользователей пока нет.";
                return string.Join(", ", Store.Users.Select(u => $"#{u.Id} {u.Login}"));
            }
        }
    }
}
