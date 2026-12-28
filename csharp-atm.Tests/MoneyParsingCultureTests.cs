using System;
using System.Globalization;
using System.Threading;
using CsharpAtm.Domain;
using Xunit;

namespace CsharpAtm.Tests;

public class MoneyParsingCultureTests
{
    [Theory]
    [InlineData("en-US", "10.50", "10.50")]
    [InlineData("en-US", "10", "10")]
    [InlineData("en-US", " 10.50 ", "10.50")]
    [InlineData("en-US", "-10.50", "-10.50")]
    [InlineData("pt-BR", "10,50", "10.50")]
    [InlineData("pt-BR", "10", "10")]
    [InlineData("pt-BR", " 10,50 ", "10.50")]
    [InlineData("pt-BR", "-10,50", "-10.50")]
    public void AmountWithTheCultureDecimalSeparatorIsAccepted(string cultureName, string amountText, string expectedAmountText)
    {
        UseCulture(cultureName);
        decimal expectedAmount = decimal.Parse(expectedAmountText, CultureInfo.InvariantCulture);
        Assert.Equal(new Money(expectedAmount), Money.Parse(amountText));
    }

    [Theory]
    [InlineData("en-US", "10,50")]
    [InlineData("en-US", "1,000")]
    [InlineData("en-US", "1,000.00")]
    [InlineData("pt-BR", "10.50")]
    [InlineData("pt-BR", "1.000")]
    [InlineData("pt-BR", "1.000,00")]
    public void AmountWithAmbiguousThousandsSeparatorIsRejected(string cultureName, string amountText)
    {
        UseCulture(cultureName);
        FormatException exception = Assert.Throws<FormatException>(() => Money.Parse(amountText));
        Assert.Equal("Invalid amount.", exception.Message);
    }

    private static void UseCulture(string cultureName)
    {
        CultureInfo culture = new CultureInfo(cultureName);
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }
}
