using System;

namespace CsharpAtm.Domain;

class BankAccount
{
    private readonly AccountNumber accountNumber;
    private readonly AccountHolder holder;
    private readonly TransactionHistory history;
    private readonly WithdrawalLimits withdrawalLimits;
    private readonly PinAuthentication pinAuthentication;
    private Money balance;

    public BankAccount(AccountNumber accountNumber, AccountHolder holder, Money openingBalance, WithdrawalLimits withdrawalLimits, PinAuthentication pinAuthentication, DateTime openedAt)
    {
        if (accountNumber == null) throw new ArgumentNullException(nameof(accountNumber));
        if (holder == null) throw new ArgumentNullException(nameof(holder));
        if (withdrawalLimits == null) throw new ArgumentNullException(nameof(withdrawalLimits));
        if (pinAuthentication == null) throw new ArgumentNullException(nameof(pinAuthentication));
        if (openingBalance == null) throw new ArgumentNullException(nameof(openingBalance));
        if (openingBalance.IsNegative()) throw new ArgumentException("Opening balance cannot be negative.");
        this.accountNumber = accountNumber;
        this.holder = holder;
        this.withdrawalLimits = withdrawalLimits;
        this.pinAuthentication = pinAuthentication;
        history = new TransactionHistory();
        balance = openingBalance;
        history.Record(TransactionType.OpeningBalance, openingBalance, balance, openedAt);
    }

    public void Authenticate(string candidatePin) => pinAuthentication.Authenticate(candidatePin);

    public void Deposit(Money amount, DateTime timestamp)
    {
        if (amount == null) throw new ArgumentNullException(nameof(amount));
        if (!amount.IsPositive()) throw new ArgumentException("Deposit must be positive.");
        balance = balance.Plus(amount);
        history.Record(TransactionType.Deposit, amount, balance, timestamp);
    }

    public void Withdraw(Money amount, DateTime timestamp)
    {
        if (amount == null) throw new ArgumentNullException(nameof(amount));
        if (!amount.IsPositive()) throw new ArgumentException("Withdrawal must be positive.");
        Money alreadyWithdrawnToday = history.WithdrawnOn(timestamp);
        withdrawalLimits.EnsureWithdrawalAllowed(amount, alreadyWithdrawnToday);
        if (balance.IsLessThan(amount)) throw new InvalidOperationException("Insufficient funds.");
        balance = balance.Minus(amount);
        history.Record(TransactionType.Withdrawal, amount, balance, timestamp);
    }

    public bool HasNumber(AccountNumber candidateNumber) => accountNumber.Equals(candidateNumber);

    public bool IsSameAccountAs(BankAccount other)
    {
        if (other == null) return false;
        return accountNumber.Equals(other.accountNumber);
    }

    public string DescribeBalance() => $"{holder} (account {accountNumber}) - balance: {balance}";

    public string DescribeStatement()
    {
        string header = DescribeBalance();
        string entries = history.ToString();
        return $"{header}\n{entries}";
    }
}
