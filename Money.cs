using System;

class Money
{
    private readonly decimal amount;

    public Money(decimal amount)
    {
        this.amount = amount;
    }

    public static Money Parse(string text)
    {
        if (!decimal.TryParse(text, out decimal value)) throw new FormatException("Invalid amount.");
        return new Money(value);
    }

    public Money Plus(Money other)
    {
        return new Money(amount + other.amount);
    }

    public Money Minus(Money other)
    {
        return new Money(amount - other.amount);
    }

    public bool IsPositive()
    {
        return amount > 0m;
    }

    public bool IsNegative()
    {
        return amount < 0m;
    }

    public bool IsLessThan(Money other)
    {
        return amount < other.amount;
    }

    public override string ToString()
    {
        return amount.ToString("C");
    }
}
