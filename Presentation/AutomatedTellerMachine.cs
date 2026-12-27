using System;
using CsharpAtm.Application;
using CsharpAtm.Domain;

namespace CsharpAtm.Presentation;

class AutomatedTellerMachine
{
    private readonly MenuOptions menuOptions;
    private readonly LoginPrompt loginPrompt;
    private readonly TransactionProcessor transactionProcessor;

    public AutomatedTellerMachine(BankingApplicationService service)
    {
        menuOptions = new MenuOptions();
        loginPrompt = new LoginPrompt(service);
        transactionProcessor = new TransactionProcessor(service);
    }

    public void Run()
    {
        AccountNumber accountNumber = loginPrompt.Authenticate();
        if (accountNumber == null) { Console.WriteLine("Session ended."); return; }
        RunMenu(accountNumber);
    }

    private void RunMenu(AccountNumber accountNumber)
    {
        bool running = true;
        while (running) running = RunOnce(accountNumber);
    }

    private bool RunOnce(AccountNumber accountNumber)
    {
        menuOptions.Print();
        Console.Write("Choose: ");
        string choiceText = Console.ReadLine();
        if (choiceText == null) return false;
        var choice = new MenuChoice(choiceText);
        if (choice.IsExit()) { Console.WriteLine("Goodbye."); return false; }
        if (!choice.IsValid()) { Console.WriteLine("Error: Invalid option. Choose a number from 1 to 5."); return true; }
        transactionProcessor.Process(choice, accountNumber);
        return true;
    }
}
