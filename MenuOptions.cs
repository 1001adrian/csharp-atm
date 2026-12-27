using System;

class MenuOptions
{
    private readonly string[] options;

    public MenuOptions()
    {
        options = new string[] { "1) Deposit", "2) Withdraw", "3) Exit" };
    }

    public void Print()
    {
        string menuLine = string.Join("  ", options);
        Console.WriteLine(menuLine);
    }
}
