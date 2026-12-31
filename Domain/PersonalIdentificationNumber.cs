using System;

namespace CsharpAtm.Domain;

class PersonalIdentificationNumber
{
    private readonly string code;

    public PersonalIdentificationNumber(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("PIN is required.");
        string trimmedCode = code.Trim();
        if (trimmedCode.Length != 4) throw new ArgumentException("PIN must have exactly four digits.");
        EnsureDigitsOnly(trimmedCode);
        this.code = trimmedCode;
    }

    public bool Matches(string candidate)
    {
        if (candidate == null) return false;
        string trimmedCandidate = candidate.Trim();
        return trimmedCandidate == code;
    }

    private void EnsureDigitsOnly(string candidate)
    {
        foreach (char character in candidate) EnsureDigit(character);
    }

    private void EnsureDigit(char character)
    {
        if (character < '0' || character > '9') throw new ArgumentException("PIN must contain digits only.");
    }
}
