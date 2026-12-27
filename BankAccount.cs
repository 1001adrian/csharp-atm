using System;

class BankAccount
{
    private readonly AccountHolder holder;
    private Money balance;

    public BankAccount(AccountHolder holder, Money openingBalance)
    {
        if (openingBalance.IsNegative()) throw new ArgumentException("Opening balance cannot be negative.");
        this.holder = holder;
        balance = openingBalance;
    }

    public void Deposit(Money amount)
    {
        if (!amount.IsPositive()) throw new ArgumentException("Deposit must be positive.");
        balance = balance.Plus(amount);
    }

    public void Withdraw(Money amount)
    {
        if (!amount.IsPositive()) throw new ArgumentException("Withdrawal must be positive.");
        if (balance.IsLessThan(amount)) throw new InvalidOperationException("Insufficient funds.");
        balance = balance.Minus(amount);
    }

    public void PrintStatement()
    {
        Console.WriteLine($"\n{holder} - balance: {balance}");
    }
}
