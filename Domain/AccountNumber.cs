using System;

namespace CsharpAtm.Domain;

class AccountNumber
{
    private readonly string number;

    public AccountNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Account number is required.");
        string trimmedNumber = number.Trim();
        EnsureDigitsOnly(trimmedNumber);
        this.number = trimmedNumber;
    }

    public override bool Equals(object other) => other is AccountNumber otherNumber && number == otherNumber.number;

    public override int GetHashCode() => number.GetHashCode();

    public override string ToString() => number;

    private void EnsureDigitsOnly(string candidate)
    {
        foreach (char character in candidate) EnsureDigit(character);
    }

    private void EnsureDigit(char character)
    {
        if (character < '0' || character > '9') throw new ArgumentException("Account number must contain digits only.");
    }
}
