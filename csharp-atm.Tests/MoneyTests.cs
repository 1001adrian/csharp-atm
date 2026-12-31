using System;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class MoneyTests : EnglishCultureTests
{
    [Fact]
    public void ParsedMoneyHasValueEquality()
    {
        Money first = Money.Parse("10.50");
        Money second = Money.Parse("10.50");
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void PlusAndMinusReturnNewInstancesWithoutMutating()
    {
        Money original = new Money(10m);
        Money increased = original.Plus(new Money(5m));
        Money decreased = original.Minus(new Money(5m));
        Assert.Equal(new Money(10m), original);
        Assert.Equal(new Money(15m), increased);
        Assert.Equal(new Money(5m), decreased);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("$10")]
    public void InvalidAmountTextIsRejected(string amountText)
    {
        FormatException exception = Assert.Throws<FormatException>(() => Money.Parse(amountText));
        Assert.Equal("Invalid amount.", exception.Message);
    }

    [Fact]
    public void AmountWithMoreThanTwoDecimalPlacesIsRejected()
    {
        FormatException exception = Assert.Throws<FormatException>(() => Money.Parse("10.999"));
        Assert.Equal("Amount must have at most two decimal places.", exception.Message);
    }

    [Fact]
    public void MoneyCannotHoldMoreThanTwoDecimalPlaces()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Money(10.999m));
        Assert.Equal("Amount must have at most two decimal places.", exception.Message);
    }
}
