using System;
using CsharpAtm.Application;
using CsharpAtm.Domain;

namespace CsharpAtm.Presentation;

class LoginPrompt
{
    private readonly BankingApplicationService service;

    public LoginPrompt(BankingApplicationService service)
    {
        this.service = service;
    }

    public AccountNumber Authenticate()
    {
        try { return AuthenticateWithAttempts(); }
        catch (Exception exception) { ReportError(exception); return null; }
    }

    private AccountNumber AuthenticateWithAttempts()
    {
        AccountNumber accountNumber = PromptAccountNumber();
        bool authenticated = TryAttempts(accountNumber);
        if (authenticated) return accountNumber;
        return null;
    }

    private AccountNumber PromptAccountNumber()
    {
        Console.Write("Account number: ");
        string accountNumberText = Console.ReadLine();
        return new AccountNumber(accountNumberText);
    }

    private bool TryAttempts(AccountNumber accountNumber)
    {
        bool authenticated = false;
        int attemptCount = 0;
        while (ShouldTryAgain(authenticated, attemptCount))
        {
            authenticated = TryOnce(accountNumber);
            attemptCount = attemptCount + 1;
        }
        return authenticated;
    }

    private bool ShouldTryAgain(bool authenticated, int attemptCount) => !authenticated && attemptCount < 3;

    private bool TryOnce(AccountNumber accountNumber)
    {
        try { ApplyAuthentication(accountNumber); return true; }
        catch (Exception exception) { ReportError(exception); return false; }
    }

    private void ApplyAuthentication(AccountNumber accountNumber)
    {
        Console.Write("PIN: ");
        string pinText = Console.ReadLine();
        service.Authenticate(accountNumber, pinText);
        Console.WriteLine("Authentication successful.");
    }

    private void ReportError(Exception exception)
    {
        string message = exception.Message;
        Console.WriteLine($"Error: {message}");
    }
}
