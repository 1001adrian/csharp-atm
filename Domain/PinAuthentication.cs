using System;

namespace CsharpAtm.Domain;

class PinAuthentication
{
    private const int MaximumFailedAttempts = 3;

    private readonly PersonalIdentificationNumber pin;
    private int failedAttemptCount;

    public PinAuthentication(PersonalIdentificationNumber pin)
    {
        if (pin == null) throw new ArgumentNullException(nameof(pin));
        this.pin = pin;
        failedAttemptCount = 0;
    }

    public void Authenticate(string candidate)
    {
        if (IsLocked()) throw new InvalidOperationException("Account is locked. Contact the bank to unlock it.");
        if (pin.Matches(candidate))
        {
            failedAttemptCount = 0;
            return;
        }
        RegisterFailedAttempt();
    }

    public bool IsLocked() => failedAttemptCount >= MaximumFailedAttempts;

    private void RegisterFailedAttempt()
    {
        failedAttemptCount = failedAttemptCount + 1;
        if (IsLocked()) throw new InvalidOperationException("Account is locked after too many failed PIN attempts.");
        int remainingAttempts = MaximumFailedAttempts - failedAttemptCount;
        throw new ArgumentException($"Invalid PIN. {remainingAttempts} attempt(s) remaining.");
    }
}
