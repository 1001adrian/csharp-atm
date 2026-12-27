using System;
using CsharpAtm.Application;

namespace CsharpAtm.Infrastructure;

class SystemClock : Clock
{
    public DateTime Now()
    {
        return DateTime.Now;
    }
}
