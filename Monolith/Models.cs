namespace Monolith
{
    // Все модели монолита лежат в одном пространстве имён и разделяют общие списки.

    internal class User
    {
        public int Id;
        public string Login = "";
        public string Password = "";
    }

    internal class Category
    {
        public int Id;
        public string Name = "";
        public bool IsIncome;      // true = приход, false = расход
    }

    internal class Account
    {
        public int Id;
        public int UserId;
        public string Name = "";   // кошелёк, карта, вклад
        public decimal Balance;
    }

    internal class Operation
    {
        public int Id;
        public int AccountId;
        public int CategoryId;
        public decimal Amount;     // всегда положительное число
        public bool IsIncome;
        public DateOnly Date;
        public string Comment = "";
    }

    // Лимит расходов на категорию в пределах месяца.
    internal class Budget
    {
        public int Id;
        public int CategoryId;
        public int Year;
        public int Month;
        public decimal Limit;
    }
}
