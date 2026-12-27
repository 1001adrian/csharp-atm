using System;
using System.Globalization;
using System.Text;

namespace CsharpAtm.Domain;

class TransactionRecord
{
    private readonly TransactionType type;
    private readonly Money amount;
    private readonly Money balanceAfter;
    private readonly DateTime timestamp;

    public TransactionRecord(TransactionType type, Money amount, Money balanceAfter, DateTime timestamp)
    {
        this.type = type;
        this.amount = amount;
        this.balanceAfter = balanceAfter;
        this.timestamp = timestamp;
    }

    public Money AddWithdrawalAmountOn(Money total, DateTime day)
    {
        Money withdrawalAmount = WithdrawalAmountOn(day);
        return total.Plus(withdrawalAmount);
    }

    private Money WithdrawalAmountOn(DateTime day)
    {
        if (type != TransactionType.Withdrawal) return Money.Zero();
        DateTime recordDay = timestamp.Date;
        DateTime requestedDay = day.Date;
        if (recordDay != requestedDay) return Money.Zero();
        return amount;
    }

    public void AppendTo(StringBuilder builder)
    {
        string line = ToString();
        builder.AppendLine(line);
    }

    public override string ToString()
    {
        string moment = timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string signedAmount = SignedAmountText();
        return $"{moment}  {type}  {signedAmount}  balance: {balanceAfter}";
    }

    private string SignedAmountText()
    {
        if (type == TransactionType.Withdrawal) return $"-{amount}";
        if (type == TransactionType.Deposit) return $"+{amount}";
        return amount.ToString();
    }
}
