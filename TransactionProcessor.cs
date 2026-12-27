using System;

class TransactionProcessor
{
    private readonly BankAccount account;

    public TransactionProcessor(BankAccount account)
    {
        this.account = account;
    }

    public void PrintStatement()
    {
        account.PrintStatement();
    }

    public bool Process(MenuChoice choice)
    {
        Console.Write("Amount: ");
        string amountText = Console.ReadLine();
        ApplySafely(choice, amountText);
        return true;
    }

    private void ApplySafely(MenuChoice choice, string amountText)
    {
        try { Apply(choice, amountText); }
        catch (Exception exception) { ReportError(exception); }
    }

    private void Apply(MenuChoice choice, string amountText)
    {
        Money amount = Money.Parse(amountText);
        choice.ApplyTo(account, amount);
    }

    private void ReportError(Exception exception)
    {
        string message = exception.Message;
        Console.WriteLine(message);
    }
}
