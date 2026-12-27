using System;
using CsharpAtm.Application;

namespace CsharpAtm.Tests;

class FixedClock : Clock
{
    private DateTime moment;

    public FixedClock(DateTime moment)
    {
        this.moment = moment;
    }

    public DateTime Now() => moment;

    public void MoveTo(DateTime newMoment)
    {
        moment = newMoment;
    }
}
