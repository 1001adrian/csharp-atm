using System;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class DepositAndWithdrawalTests : EnglishCultureTests
{
    [Fact]
    public void DepositIncreasesTheBalance()
    {
        BankAccount account = DemoAccounts.Create();
        account.Deposit(new Money(250.50m), DemoAccounts.OpeningMoment());
        Assert.Equal("Ana (account 1001) - balance: $750.50", account.DescribeBalance());
    }

    [Fact]
    public void WithdrawalDecreasesTheBalance()
    {
        BankAccount account = DemoAccounts.Create();
        account.Withdraw(new Money(100m), DemoAccounts.OpeningMoment());
        Assert.Equal("Ana (account 1001) - balance: $400.00", account.DescribeBalance());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void DepositMustBePositive(decimal amount)
    {
        BankAccount account = DemoAccounts.Create();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => account.Deposit(new Money(amount), DemoAccounts.OpeningMoment()));
        Assert.Equal("Deposit must be positive.", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void WithdrawalMustBePositive(decimal amount)
    {
        BankAccount account = DemoAccounts.Create();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => account.Withdraw(new Money(amount), DemoAccounts.OpeningMoment()));
        Assert.Equal("Withdrawal must be positive.", exception.Message);
    }

    [Fact]
    public void WithdrawalAboveTheBalanceIsRejectedForInsufficientFunds()
    {
        BankAccount account = DemoAccounts.Create();
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(600m), DemoAccounts.OpeningMoment()));
        Assert.Equal("Insufficient funds.", exception.Message);
    }

    [Fact]
    public void RejectedWithdrawalLeavesBalanceAndHistoryUnchanged()
    {
        BankAccount account = DemoAccounts.Create();
        string statementBefore = account.DescribeStatement();
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(600m), DemoAccounts.OpeningMoment()));
        Assert.Equal(statementBefore, account.DescribeStatement());
    }

    [Fact]
    public void RejectedDepositLeavesBalanceAndHistoryUnchanged()
    {
        BankAccount account = DemoAccounts.Create();
        string statementBefore = account.DescribeStatement();
        Assert.Throws<ArgumentException>(() => account.Deposit(new Money(0m), DemoAccounts.OpeningMoment()));
        Assert.Equal(statementBefore, account.DescribeStatement());
    }

    [Fact]
    public void DepositBeyondTheDecimalRangeIsADomainErrorAndChangesNothing()
    {
        BankAccount account = DemoAccounts.Create();
        string statementBefore = account.DescribeStatement();
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Deposit(new Money(decimal.MaxValue), DemoAccounts.OpeningMoment()));
        Assert.Equal("Amount is too large.", exception.Message);
        Assert.Equal(statementBefore, account.DescribeStatement());
    }
}
