using System;
using CsharpAtm.Domain;

namespace CsharpAtm.Application;

class BankingApplicationService
{
    private readonly BankAccountRepository repository;
    private readonly Clock clock;

    public BankingApplicationService(BankAccountRepository repository, Clock clock)
    {
        if (repository == null) throw new ArgumentNullException(nameof(repository));
        if (clock == null) throw new ArgumentNullException(nameof(clock));
        this.repository = repository;
        this.clock = clock;
    }

    public void Authenticate(AccountNumber accountNumber, string candidatePin)
    {
        BankAccount account = repository.FindByNumber(accountNumber);
        try { account.Authenticate(candidatePin); }
        finally { repository.Save(account); }
    }

    public void Deposit(AccountNumber accountNumber, string amountText)
    {
        BankAccount account = repository.FindByNumber(accountNumber);
        Money amount = Money.Parse(amountText);
        DateTime timestamp = clock.Now();
        account.Deposit(amount, timestamp);
        repository.Save(account);
    }

    public void Withdraw(AccountNumber accountNumber, string amountText)
    {
        BankAccount account = repository.FindByNumber(accountNumber);
        Money amount = Money.Parse(amountText);
        DateTime timestamp = clock.Now();
        account.Withdraw(amount, timestamp);
        repository.Save(account);
    }

    public string DescribeBalance(AccountNumber accountNumber)
    {
        BankAccount account = repository.FindByNumber(accountNumber);
        return account.DescribeBalance();
    }

    public string DescribeStatement(AccountNumber accountNumber)
    {
        BankAccount account = repository.FindByNumber(accountNumber);
        return account.DescribeStatement();
    }
}
