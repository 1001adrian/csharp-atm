using System;
using CsharpAtm.Application;
using CsharpAtm.Domain;
using CsharpAtm.Infrastructure;
using Xunit;

namespace CsharpAtm.Tests;

public class RepositoryAndServiceTests : EnglishCultureTests
{
    [Fact]
    public void RepositoryReplacesTheAccountWithTheSameNumber()
    {
        var repository = new InMemoryBankAccountRepository();
        repository.Save(DemoAccounts.Create());
        BankAccount replacement = DemoAccounts.CreateWithOpeningBalance(new Money(900m));
        repository.Save(replacement);
        BankAccount found = repository.FindByNumber(new AccountNumber("1001"));
        Assert.Same(replacement, found);
    }

    [Fact]
    public void UnknownAccountNumberFailsWithTheGenericLoginError()
    {
        var repository = new InMemoryBankAccountRepository();
        repository.Save(DemoAccounts.Create());
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => repository.FindByNumber(new AccountNumber("9999")));
        Assert.Equal("Invalid account number or PIN.", exception.Message);
    }

    [Fact]
    public void FailedPinAttemptThroughTheServiceStillSavesTheAccount()
    {
        var innerRepository = new InMemoryBankAccountRepository();
        innerRepository.Save(DemoAccounts.Create());
        var recordingRepository = new RecordingBankAccountRepository(innerRepository);
        var service = new BankingApplicationService(recordingRepository, new FixedClock(DemoAccounts.OpeningMoment()));
        Assert.Throws<ArgumentException>(() => service.Authenticate(new AccountNumber("1001"), "0000"));
        Assert.Equal(1, recordingRepository.SaveCount());
    }

    [Fact]
    public void ServiceDepositAndWithdrawalParseAmountTextAndUseTheClock()
    {
        var repository = new InMemoryBankAccountRepository();
        repository.Save(DemoAccounts.Create());
        var clock = new FixedClock(DemoAccounts.OpeningMoment());
        var service = new BankingApplicationService(repository, clock);
        service.Deposit(new AccountNumber("1001"), "250.50");
        service.Withdraw(new AccountNumber("1001"), "100");
        Assert.Equal("Ana (account 1001) - balance: $650.50", service.DescribeBalance(new AccountNumber("1001")));
        string statement = service.DescribeStatement(new AccountNumber("1001"));
        Assert.Contains("2026-12-27 11:45:00  Deposit  +$250.50  balance: $750.50", statement);
        Assert.Contains("2026-12-27 11:45:00  Withdrawal  -$100.00  balance: $650.50", statement);
    }

    [Fact]
    public void ServiceRejectsInvalidAmountTextWithoutChangingTheBalance()
    {
        var repository = new InMemoryBankAccountRepository();
        repository.Save(DemoAccounts.Create());
        var service = new BankingApplicationService(repository, new FixedClock(DemoAccounts.OpeningMoment()));
        FormatException exception = Assert.Throws<FormatException>(() => service.Deposit(new AccountNumber("1001"), "abc"));
        Assert.Equal("Invalid amount.", exception.Message);
        Assert.Equal("Ana (account 1001) - balance: $500.00", service.DescribeBalance(new AccountNumber("1001")));
    }
}
