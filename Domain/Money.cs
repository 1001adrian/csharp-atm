using System;
using System.Globalization;

namespace CsharpAtm.Domain;

class Money
{
    private readonly decimal amount;

    public Money(decimal amount)
    {
        if (amount != decimal.Round(amount, 2)) throw new ArgumentException("Amount must have at most two decimal places.");
        this.amount = amount;
    }

    public static Money Zero() => new Money(0m);

    public static Money Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Invalid amount.");
        string trimmedText = text.Trim();
        NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
        bool parsed = decimal.TryParse(trimmedText, styles, CultureInfo.CurrentCulture, out decimal value);
        if (!parsed) throw new FormatException("Invalid amount.");
        if (value != decimal.Round(value, 2)) throw new FormatException("Amount must have at most two decimal places.");
        return new Money(value);
    }

    public Money Plus(Money other)
    {
        try { return new Money(amount + other.amount); }
        catch (OverflowException) { throw new InvalidOperationException("Amount is too large."); }
    }

    public Money Minus(Money other)
    {
        try { return new Money(amount - other.amount); }
        catch (OverflowException) { throw new InvalidOperationException("Amount is too large."); }
    }

    public bool IsPositive() => amount > 0m;

    public bool IsNegative() => amount < 0m;

    public bool IsLessThan(Money other) => amount < other.amount;

    public bool IsGreaterThan(Money other) => amount > other.amount;

    public override bool Equals(object other) => other is Money otherMoney && amount == otherMoney.amount;

    public override int GetHashCode() => amount.GetHashCode();

    public override string ToString() => amount.ToString("C", CultureInfo.CurrentCulture);
}
