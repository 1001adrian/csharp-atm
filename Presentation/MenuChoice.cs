namespace CsharpAtm.Presentation;

class MenuChoice
{
    private readonly string choice;

    public MenuChoice(string choiceText)
    {
        choice = choiceText == null ? string.Empty : choiceText.Trim();
    }

    public bool IsExit() => choice == "5";

    public bool IsValid() => IsDeposit() || IsWithdraw() || IsBalance() || IsStatement();

    public bool IsDeposit() => choice == "1";

    public bool IsWithdraw() => choice == "2";

    public bool IsBalance() => choice == "3";

    public bool IsStatement() => choice == "4";
}
