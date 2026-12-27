using System;
using CsharpAtm.Domain;

namespace CsharpAtm.Tests;

static class DemoAccounts
{
    public static DateTime OpeningMoment() => new DateTime(2026, 12, 27, 11, 45, 0);

    public static DateTime NextDayMoment() => new DateTime(2026, 12, 28, 9, 0, 0);

    public static BankAccount Create() => CreateWithOpeningBalance(new Money(500m));

    public static BankAccount CreateWithOpeningBalance(Money openingBalance)
    {
        var accountNumber = new AccountNumber("1001");
        var holder = new AccountHolder("Ana");
        var withdrawalLimits = new WithdrawalLimits(new Money(1000m), new Money(2000m));
        var pin = new PersonalIdentificationNumber("1234");
        var pinAuthentication = new PinAuthentication(pin);
        return new BankAccount(accountNumber, holder, openingBalance, withdrawalLimits, pinAuthentication, OpeningMoment());
    }
}
