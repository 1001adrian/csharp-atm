using System;

namespace CsharpAtm.Presentation;

class MenuOptions
{
    private readonly string[] options;

    public MenuOptions()
    {
        options = new string[] { "1) Deposit", "2) Withdraw", "3) Balance", "4) Statement", "5) Exit" };
    }

    public void Print()
    {
        string menuLine = string.Join("  ", options);
        Console.WriteLine(menuLine);
    }
}
