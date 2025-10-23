using DZ06.Enums;
namespace DZ06.Classes
{
    public partial class BankAccount
    {
        // Геттеры
        public string GetAccountNumber()
        {
            return _accountNumber;
        }
        public decimal GetBalance()
        {
            return _balance;
        }
        public BankAccountType GetAccountType()
        {
            return _accountType;
        }
        // Сеттеры
        public void SetAccountNumber(string accountNumber)
        {
            _accountNumber = accountNumber;
        }
        public void SetBalance(decimal balance)
        {
            _balance = balance;
        }
        public void SetAccountType(BankAccountType accountType)
        {
            _accountType = accountType;
        }
        // Вывод информации
        public override string ToString()
        {
            return $"Номер счёта: {_accountNumber}, Баланс: {_balance:C}, Тип счёта: {_accountType}";
        }
        //Генерация следующего уникального номера счёта
        private static string GenerateNextAccountNumber()
        {
            return (_nextAccountNumber++).ToString();
        }
        //Упражнение 7.3:
        //Положить на счет
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
            }
        }
        //Снять со счета
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
                return true;
            }
            return false;
        }





    }

}