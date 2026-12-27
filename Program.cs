using System;

class BankAccount
{
    public string Holder { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string holder, decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(holder))
            throw new ArgumentException("Holder is required.");
        if (openingBalance < 0)
            throw new ArgumentException("Opening balance cannot be negative.");
        Holder = holder;
        Balance = openingBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit must be positive.");
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal must be positive.");
        if (amount > Balance) throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
    }
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("Ana", 500m);
        while (true)
        {
            Console.WriteLine($"\n{account.Holder} - balance: {account.Balance:C}");
            Console.WriteLine("1) Deposit  2) Withdraw  3) Exit");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();
            if (choice == "3") break;
            if (choice != "1" && choice != "2") continue;
            Console.Write("Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Invalid amount.");
                continue;
            }
            try
            {
                if (choice == "1") account.Deposit(amount);
                else account.Withdraw(amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
