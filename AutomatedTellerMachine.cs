using System;

class AutomatedTellerMachine
{
    private readonly MenuOptions menuOptions;
    private readonly TransactionProcessor transactionProcessor;

    public AutomatedTellerMachine(BankAccount account)
    {
        menuOptions = new MenuOptions();
        transactionProcessor = new TransactionProcessor(account);
    }

    public void Run()
    {
        bool running = true;
        while (running) running = RunOnce();
    }

    private bool RunOnce()
    {
        transactionProcessor.PrintStatement();
        menuOptions.Print();
        Console.Write("Choose: ");
        string choiceText = Console.ReadLine();
        var choice = new MenuChoice(choiceText);
        if (choice.IsExit()) return false;
        if (!choice.IsValid()) return true;
        return transactionProcessor.Process(choice);
    }
}
