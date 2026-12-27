using System.Globalization;
using System.Threading;

namespace CsharpAtm.Tests;

public abstract class EnglishCultureTests
{
    protected EnglishCultureTests()
    {
        CultureInfo english = new CultureInfo("en-US");
        Thread.CurrentThread.CurrentCulture = english;
        Thread.CurrentThread.CurrentUICulture = english;
    }
}
