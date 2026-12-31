using System;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class AuthenticationTests : EnglishCultureTests
{
    [Fact]
    public void CorrectPinAuthenticates()
    {
        BankAccount account = DemoAccounts.Create();
        account.Authenticate("1234");
    }

    [Fact]
    public void WrongPinReportsRemainingAttempts()
    {
        BankAccount account = DemoAccounts.Create();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        Assert.Equal("Invalid PIN. 2 attempt(s) remaining.", exception.Message);
    }

    [Fact]
    public void CorrectPinAfterOneFailureResetsTheFailureCount()
    {
        BankAccount account = DemoAccounts.Create();
        Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        account.Authenticate("1234");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        Assert.Equal("Invalid PIN. 2 attempt(s) remaining.", exception.Message);
    }

    [Fact]
    public void ThirdWrongPinLocksTheAccount()
    {
        BankAccount account = DemoAccounts.Create();
        Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Authenticate("0000"));
        Assert.Equal("Account is locked after too many failed PIN attempts.", exception.Message);
    }

    [Fact]
    public void CorrectPinIsRejectedAfterLockout()
    {
        BankAccount account = DemoAccounts.Create();
        Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        Assert.Throws<ArgumentException>(() => account.Authenticate("0000"));
        Assert.Throws<InvalidOperationException>(() => account.Authenticate("0000"));
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => account.Authenticate("1234"));
        Assert.Equal("Account is locked. Contact the bank to unlock it.", exception.Message);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("abcd")]
    [InlineData("")]
    public void MalformedCandidatePinCountsAsFailedAttempt(string candidatePin)
    {
        BankAccount account = DemoAccounts.Create();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => account.Authenticate(candidatePin));
        Assert.Equal("Invalid PIN. 2 attempt(s) remaining.", exception.Message);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("12345")]
    public void StoredPinMustHaveExactlyFourDigits(string code)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PersonalIdentificationNumber(code));
        Assert.Equal("PIN must have exactly four digits.", exception.Message);
    }

    [Fact]
    public void StoredPinMustContainDigitsOnly()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PersonalIdentificationNumber("12a4"));
        Assert.Equal("PIN must contain digits only.", exception.Message);
    }

    [Fact]
    public void StoredPinMustContainAsciiDigitsOnly()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PersonalIdentificationNumber("\u0661\u0662\u0663\u0664"));
        Assert.Equal("PIN must contain digits only.", exception.Message);
    }
}
