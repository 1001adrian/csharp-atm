using System;
using CsharpAtm.Application;
using CsharpAtm.Domain;

namespace CsharpAtm.Presentation;

class TransactionProcessor
{
    private readonly BankingApplicationService service;

    public TransactionProcessor(BankingApplicationService service)
    {
        this.service = service;
    }

    public void Process(MenuChoice choice, AccountNumber accountNumber)
    {
        try { Dispatch(choice, accountNumber); }
        catch (Exception exception) { ReportError(exception); }
    }

    private void Dispatch(MenuChoice choice, AccountNumber accountNumber)
    {
        if (choice.IsDeposit()) Deposit(accountNumber);
        if (choice.IsWithdraw()) Withdraw(accountNumber);
        if (choice.IsBalance()) ShowBalance(accountNumber);
        if (choice.IsStatement()) ShowStatement(accountNumber);
    }

    private void Deposit(AccountNumber accountNumber)
    {
        string amountText = PromptAmount();
        service.Deposit(accountNumber, amountText);
        Confirm(accountNumber, "Deposit completed.");
    }

    private void Withdraw(AccountNumber accountNumber)
    {
        string amountText = PromptAmount();
        service.Withdraw(accountNumber, amountText);
        Confirm(accountNumber, "Withdrawal completed.");
    }

    private void Confirm(AccountNumber accountNumber, string message)
    {
        Console.WriteLine(message);
        ShowBalance(accountNumber);
    }

    private void ShowBalance(AccountNumber accountNumber)
    {
        string balanceText = service.DescribeBalance(accountNumber);
        Console.WriteLine(balanceText);
    }

    private void ShowStatement(AccountNumber accountNumber)
    {
        string statementText = service.DescribeStatement(accountNumber);
        Console.WriteLine(statementText);
    }

    private string PromptAmount()
    {
        Console.Write("Amount: ");
        return Console.ReadLine();
    }

    private void ReportError(Exception exception)
    {
        string message = exception.Message;
        Console.WriteLine($"Error: {message}");
    }
}
