using System;
using System.Collections.Generic;
using CsharpAtm.Domain;

namespace CsharpAtm.Infrastructure;

class InMemoryBankAccountRepository : BankAccountRepository
{
    private readonly List<BankAccount> accounts;

    public InMemoryBankAccountRepository()
    {
        accounts = new List<BankAccount>();
    }

    public BankAccount FindByNumber(AccountNumber accountNumber)
    {
        BankAccount found = null;
        foreach (BankAccount account in accounts) found = MatchOrKeep(account, accountNumber, found);
        return RequireFound(found);
    }

    public void Save(BankAccount account)
    {
        RemoveExisting(account);
        accounts.Add(account);
    }

    private BankAccount MatchOrKeep(BankAccount account, AccountNumber accountNumber, BankAccount currentMatch)
    {
        if (account.HasNumber(accountNumber)) return account;
        return currentMatch;
    }

    private BankAccount RequireFound(BankAccount account)
    {
        if (account == null) throw new InvalidOperationException("Invalid account number or PIN.");
        return account;
    }

    private void RemoveExisting(BankAccount account)
    {
        for (int index = accounts.Count - 1; index >= 0; index = index - 1) RemoveIfSame(index, account);
    }

    private void RemoveIfSame(int index, BankAccount account)
    {
        BankAccount existing = accounts[index];
        if (existing.IsSameAccountAs(account)) accounts.RemoveAt(index);
    }
}
