using System;

namespace CsharpAtm.Domain;

class WithdrawalLimits
{
    private readonly Money perOperationLimit;
    private readonly Money dailyLimit;

    public WithdrawalLimits(Money perOperationLimit, Money dailyLimit)
    {
        if (perOperationLimit == null) throw new ArgumentNullException(nameof(perOperationLimit));
        if (dailyLimit == null) throw new ArgumentNullException(nameof(dailyLimit));
        if (!perOperationLimit.IsPositive()) throw new ArgumentException("Per-operation withdrawal limit must be positive.");
        if (!dailyLimit.IsPositive()) throw new ArgumentException("Daily withdrawal limit must be positive.");
        if (dailyLimit.IsLessThan(perOperationLimit)) throw new ArgumentException("Daily withdrawal limit cannot be lower than the per-operation limit.");
        this.perOperationLimit = perOperationLimit;
        this.dailyLimit = dailyLimit;
    }

    public void EnsureWithdrawalAllowed(Money amount, Money alreadyWithdrawnToday)
    {
        if (amount.IsGreaterThan(perOperationLimit)) throw new InvalidOperationException($"Withdrawal exceeds the per-operation limit of {perOperationLimit}.");
        Money totalToday = alreadyWithdrawnToday.Plus(amount);
        if (totalToday.IsGreaterThan(dailyLimit)) throw new InvalidOperationException($"Withdrawal exceeds the daily limit of {dailyLimit}.");
    }
}
