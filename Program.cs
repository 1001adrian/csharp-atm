using System;
using CsharpAtm.Application;
using CsharpAtm.Domain;
using CsharpAtm.Infrastructure;
using CsharpAtm.Presentation;

namespace CsharpAtm;

class Program
{
    static void Main()
    {
        var repository = new InMemoryBankAccountRepository();
        var clock = new SystemClock();
        SeedDemoAccount(repository, clock);
        var service = new BankingApplicationService(repository, clock);
        var machine = new AutomatedTellerMachine(service);
        machine.Run();
    }

    private static void SeedDemoAccount(BankAccountRepository repository, Clock clock)
    {
        var accountNumber = new AccountNumber("1001");
        var holder = new AccountHolder("Ana");
        var openingBalance = new Money(500m);
        var perOperationLimit = new Money(1000m);
        var dailyLimit = new Money(2000m);
        var withdrawalLimits = new WithdrawalLimits(perOperationLimit, dailyLimit);
        var pin = new PersonalIdentificationNumber("1234");
        var pinAuthentication = new PinAuthentication(pin);
        DateTime openedAt = clock.Now();
        var account = new BankAccount(accountNumber, holder, openingBalance, withdrawalLimits, pinAuthentication, openedAt);
        repository.Save(account);
    }
}
