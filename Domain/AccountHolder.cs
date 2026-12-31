using System;

namespace CsharpAtm.Domain;

class AccountHolder
{
    private readonly string name;

    public AccountHolder(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Holder is required.");
        string trimmedName = name.Trim();
        EnsurePrintable(trimmedName);
        this.name = trimmedName;
    }

    public override bool Equals(object other) => other is AccountHolder otherHolder && name == otherHolder.name;

    public override int GetHashCode() => name.GetHashCode();

    public override string ToString() => name;

    private void EnsurePrintable(string candidate)
    {
        foreach (char character in candidate) EnsurePrintableCharacter(character);
    }

    private void EnsurePrintableCharacter(char character)
    {
        if (char.IsControl(character)) throw new ArgumentException("Holder must not contain control characters.");
        if (IsBidirectionalControl(character)) throw new ArgumentException("Holder must not contain control characters.");
    }

    private bool IsBidirectionalControl(char character)
    {
        if (character >= '\u202a' && character <= '\u202e') return true;
        return character >= '\u2066' && character <= '\u2069';
    }
}
