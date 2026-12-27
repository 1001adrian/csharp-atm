using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class StatementTests : EnglishCultureTests
{
    [Fact]
    public void StatementRightAfterOpeningShowsOnlyTheOpeningBalance()
    {
        BankAccount account = DemoAccounts.Create();
        string expected = "Ana (account 1001) - balance: $500.00\n"
            + "2026-12-27 11:45:00  OpeningBalance  $500.00  balance: $500.00";
        Assert.Equal(expected, account.DescribeStatement());
    }

    [Fact]
    public void StatementShowsSignedAmountsAndResultingBalancesInOrder()
    {
        BankAccount account = DemoAccounts.Create();
        account.Deposit(new Money(250.50m), DemoAccounts.OpeningMoment());
        account.Withdraw(new Money(100m), DemoAccounts.OpeningMoment());
        string expected = "Ana (account 1001) - balance: $650.50\n"
            + "2026-12-27 11:45:00  OpeningBalance  $500.00  balance: $500.00\n"
            + "2026-12-27 11:45:00  Deposit  +$250.50  balance: $750.50\n"
            + "2026-12-27 11:45:00  Withdrawal  -$100.00  balance: $650.50";
        Assert.Equal(expected, account.DescribeStatement());
    }

    [Fact]
    public void BalanceInquiryAddsNoHistoryEntry()
    {
        BankAccount account = DemoAccounts.Create();
        string statementBefore = account.DescribeStatement();
        account.DescribeBalance();
        Assert.Equal(statementBefore, account.DescribeStatement());
    }
}
