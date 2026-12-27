using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpAtm.Domain;

class TransactionHistory
{
    private readonly List<TransactionRecord> records;

    public TransactionHistory()
    {
        records = new List<TransactionRecord>();
    }

    public void Record(TransactionType type, Money amount, Money balanceAfter, DateTime timestamp)
    {
        var record = new TransactionRecord(type, amount, balanceAfter, timestamp);
        records.Add(record);
    }

    public Money WithdrawnOn(DateTime day)
    {
        Money total = Money.Zero();
        foreach (TransactionRecord record in records) total = record.AddWithdrawalAmountOn(total, day);
        return total;
    }

    public override string ToString()
    {
        if (records.Count == 0) return "No transactions yet.";
        var builder = new StringBuilder();
        foreach (TransactionRecord record in records) record.AppendTo(builder);
        string text = builder.ToString();
        return text.TrimEnd();
    }
}
