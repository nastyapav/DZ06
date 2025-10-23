using System;
using DZ06.Enums;
namespace DZ06.Classes;
    public partial class BankAccount
{
    private static long _nextAccountNumber = 1000000000;
    private string _accountNumber;
    private decimal _balance;
    private BankAccountType _accountType;
    public BankAccount(string accountNumber, decimal balance, BankAccountType accountType)
    {
        _accountNumber = accountNumber;
        _balance = balance;
        _accountType = accountType;
    }
    //Перегрузка
    public BankAccount(decimal balance, BankAccountType accountType)
    {
        _accountNumber = GenerateNextAccountNumber();
        _balance = balance;
        _accountType = accountType;
    }
}
