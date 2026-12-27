class MenuChoice
{
    private readonly string choice;

    public MenuChoice(string choiceText)
    {
        choice = choiceText ?? string.Empty;
    }

    public bool IsExit()
    {
        return choice == "3";
    }

    public bool IsValid()
    {
        return IsDeposit() || IsWithdraw();
    }

    public void ApplyTo(BankAccount account, Money amount)
    {
        if (IsDeposit()) account.Deposit(amount);
        if (IsWithdraw()) account.Withdraw(amount);
    }

    private bool IsDeposit()
    {
        return choice == "1";
    }

    private bool IsWithdraw()
    {
        return choice == "2";
    }
}
