using System;
using DZ06.Classes;
using DZ06.Enums;
namespace DZ06
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Упражнение 7.1:");
            var account = new BankAccount("1234567890", 15000.75m, BankAccountType.Сберегательный);
            Console.WriteLine(account.ToString());
            account.SetBalance(20000.00m);
            Console.WriteLine("После изменения баланса:");
            Console.WriteLine(account.ToString());
            Console.WriteLine("\nУпражнение 7.2:");
            var autoAccount1 = new BankAccount(10000m, BankAccountType.Текущий);
            var autoAccount2 = new BankAccount(25000m, BankAccountType.Сберегательный);
            Console.WriteLine("Счёт 1 (автоматический номер):");
            Console.WriteLine(autoAccount1.ToString());
            Console.WriteLine("Счёт 2 (автоматический номер):");
            Console.WriteLine(autoAccount2.ToString());
            if (autoAccount1.GetAccountNumber() != autoAccount2.GetAccountNumber())
            {
                Console.WriteLine("\n✅ Номера счетов уникальны!");
            }
            else
            {
                Console.WriteLine("\n❌ Ошибка: номера совпадают!");
            }
            var b1 = new Building(30.0, 10, 200, 4);
            var b2 = new Building(24.5, 7, 84, 2);
            Console.WriteLine($"\nДомашнее задание 7.1:\n{b1}\n{b2}");
            



        }
    }
}