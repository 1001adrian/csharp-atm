using System;

class AccountHolder
{
    private readonly string name;

    public AccountHolder(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Holder is required.");
        this.name = name;
    }

    public override string ToString()
    {
        return name;
    }
}
