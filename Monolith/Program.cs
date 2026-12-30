namespace Monolith
{
    // Монолит «учёт личных финансов»: 6 модулей в одном процессе и с одним общим
    // хранилищем Store. Запуск — обычная консоль, данные in-memory.
    internal class Program
    {
        private static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== учёт личных финансов (монолит) ===");
                Console.WriteLine("1. зарегистрировать пользователя");
                Console.WriteLine("2. список пользователей");
                Console.WriteLine("3. добавить категорию (до=1, рас=0)");
                Console.WriteLine("4. список категорий");
                Console.WriteLine("5. создать счёт");
                Console.WriteLine("6. список счетов");
                Console.WriteLine("7. провести операцию");
                Console.WriteLine("8. список операций");
                Console.WriteLine("9. задать лимит расходов по категории");
                Console.WriteLine("10. статус лимитов");
                Console.WriteLine("11. отчёт за месяц");
                Console.WriteLine("0. выход");
                Console.Write("> ");

                string key = Console.ReadLine()?.Trim() ?? "";
                if (key == "0")
                {
                    Console.WriteLine("пока");
                    break;
                }

                string answer = key switch
                {
                    "1" => UsersModule.Register(Read("логин"), Read("пароль")),
                    "2" => UsersModule.ListUsers(),
                    "3" => CategoriesModule.Add(Read("название категории"), Read("это доход? (y/n)").StartsWith("y")),
                    "4" => CategoriesModule.ListAll(),
                    "5" => AccountsModule.Add(ReadInt("номер пользователя"), Read("название счёта")),
                    "6" => AccountsModule.ListAll(),
                    "7" => OperationsModule.Add(ReadInt("номер счёта"), ReadInt("номер категории"), ReadDec("сумма"), Read("комментарий")),
                    "8" => OperationsModule.ListAll(),
                    "9" => BudgetsModule.Set(ReadInt("номер категории"), ReadDec("лимит")),
                    "10" => BudgetsModule.Status(),
                    "11" => ReportsModule.MonthReport(),
                    _ => "нет такого пункта"
                };
                Console.WriteLine(answer);
            }
        }

        private static string Read(string what)
        {
            Console.Write($"{what}: ");
            return Console.ReadLine()?.Trim() ?? "";
        }

        private static int ReadInt(string what)
        {
            return int.TryParse(Read(what), out int value) ? value : -1;
        }

        private static decimal ReadDec(string what)
        {
            return decimal.TryParse(Read(what), out decimal value) ? value : 0;
        }
    }
}
