using System;

namespace CsharpAtm.Domain;

class AccountHolder
{
    private readonly string name;

    public AccountHolder(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Holder is required.");
        this.name = name.Trim();
    }

    public override bool Equals(object other) => other is AccountHolder otherHolder && name == otherHolder.name;

    public override int GetHashCode() => name.GetHashCode();

    public override string ToString() => name;
}
