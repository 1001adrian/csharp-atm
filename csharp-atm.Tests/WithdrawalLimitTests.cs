using System;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class WithdrawalLimitTests : EnglishCultureTests
{
    [Fact]
    public void WithdrawalAboveThePerOperationLimitIsRejected()
    {
        BankAccount account = DemoAccounts.CreateWithOpeningBalance(new Money(5000m));
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(1000.01m), DemoAccounts.OpeningMoment()));
        Assert.Equal("Withdrawal exceeds the per-operation limit of $1,000.00.", exception.Message);
    }

    [Fact]
    public void PerOperationLimitIsCheckedBeforeInsufficientFunds()
    {
        BankAccount account = DemoAccounts.Create();
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(1000.01m), DemoAccounts.OpeningMoment()));
        Assert.Equal("Withdrawal exceeds the per-operation limit of $1,000.00.", exception.Message);
    }

    [Fact]
    public void WithdrawalAtThePerOperationLimitSucceeds()
    {
        BankAccount account = DemoAccounts.CreateWithOpeningBalance(new Money(5000m));
        account.Withdraw(new Money(1000m), DemoAccounts.OpeningMoment());
        Assert.Equal("Ana (account 1001) - balance: $4,000.00", account.DescribeBalance());
    }

    [Fact]
    public void WithdrawalsUpToTheDailyLimitSucceedAndTheNextCentIsRejected()
    {
        BankAccount account = DemoAccounts.Create();
        account.Deposit(new Money(2000m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(1000m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(1000m), DemoAccounts.OpeningMoment());
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(0.01m), DemoAccounts.OpeningMoment()));
        Assert.Equal("Withdrawal exceeds the daily limit of $2,000.00.", exception.Message);
    }

    [Fact]
    public void DailyLimitOnlySumsWithdrawalsFromTheSameCalendarDay()
    {
        BankAccount account = DemoAccounts.Create();
        account.Deposit(new Money(2000m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(1000m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(1000m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(0.01m), DemoAccounts.NextDayMoment());
        Assert.Equal("Ana (account 1001) - balance: $499.99", account.DescribeBalance());
    }

    [Fact]
    public void DailyLimitCannotBeLowerThanThePerOperationLimit()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new WithdrawalLimits(new Money(1000m), new Money(500m)));
        Assert.Equal("Daily withdrawal limit cannot be lower than the per-operation limit.", exception.Message);
    }

    [Theory]
    [InlineData(0, 2000)]
    [InlineData(1000, 0)]
    public void LimitsMustBePositive(decimal perOperationLimit, decimal dailyLimit)
    {
        Assert.Throws<ArgumentException>(() => new WithdrawalLimits(new Money(perOperationLimit), new Money(dailyLimit)));
    }
}
