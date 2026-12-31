using System;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class DomainValidationTests : EnglishCultureTests
{
    [Fact]
    public void OpeningBalanceCannotBeNegative()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => DemoAccounts.CreateWithOpeningBalance(new Money(-1m)));
        Assert.Equal("Opening balance cannot be negative.", exception.Message);
    }

    [Fact]
    public void HolderNameIsRequired()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AccountHolder(" "));
        Assert.Equal("Holder is required.", exception.Message);
    }

    [Theory]
    [InlineData("Ana\u001b[2JFake")]
    [InlineData("Ana\nFake balance")]
    [InlineData("Ana\u202eFake")]
    public void HolderNameMustNotContainControlCharacters(string name)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AccountHolder(name));
        Assert.Equal("Holder must not contain control characters.", exception.Message);
    }

    [Fact]
    public void AccountNumberIsRequired()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AccountNumber(""));
        Assert.Equal("Account number is required.", exception.Message);
    }

    [Fact]
    public void AccountNumberMustContainDigitsOnly()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AccountNumber("10a1"));
        Assert.Equal("Account number must contain digits only.", exception.Message);
    }

    [Fact]
    public void AccountNumberMustContainAsciiDigitsOnly()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AccountNumber("\u0661\u0660\u0660\u0661"));
        Assert.Equal("Account number must contain digits only.", exception.Message);
    }
}
