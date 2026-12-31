using System;
using System.IO;
using CsharpAtm.Application;
using CsharpAtm.Infrastructure;
using CsharpAtm.Presentation;
using Xunit;

namespace CsharpAtm.Tests;

public class LoginPromptTests : EnglishCultureTests
{
    [Fact]
    public void FailedLoginLooksTheSameForKnownAndUnknownAccounts()
    {
        string knownAccountOutput = RunLogin("1001\n0000\n0000\n0000\n");
        string unknownAccountOutput = RunLogin("9999\n0000\n0000\n0000\n");
        Assert.Equal(unknownAccountOutput, knownAccountOutput);
        Assert.Contains("Error: Invalid account number or PIN. 2 attempt(s) remaining.", knownAccountOutput);
        Assert.DoesNotContain("Invalid PIN", knownAccountOutput);
        Assert.DoesNotContain("locked", knownAccountOutput);
    }

    [Fact]
    public void CorrectPinStillAuthenticatesThroughThePrompt()
    {
        string output = RunLogin("1001\n1234\n");
        Assert.Contains("Authentication successful.", output);
    }

    private string RunLogin(string inputText)
    {
        var repository = new InMemoryBankAccountRepository();
        repository.Save(DemoAccounts.Create());
        var service = new BankingApplicationService(repository, new FixedClock(DemoAccounts.OpeningMoment()));
        var prompt = new LoginPrompt(service);
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        var capturedOutput = new StringWriter();
        try
        {
            Console.SetIn(new StringReader(inputText));
            Console.SetOut(capturedOutput);
            prompt.Authenticate();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
        return capturedOutput.ToString();
    }
}
