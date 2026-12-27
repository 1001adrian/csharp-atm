class Program
{
    static void Main()
    {
        var holder = new AccountHolder("Ana");
        var openingBalance = new Money(500m);
        var account = new BankAccount(holder, openingBalance);
        var machine = new AutomatedTellerMachine(account);
        machine.Run();
    }
}
