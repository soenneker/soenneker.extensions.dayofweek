using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.DayOfWeek.Tests;

public sealed class DayOfWeekExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Character_and_letter_agree_for_all_days()
    {
        foreach (var day in new[] { Soenneker.Enums.DayOfWeek.DayOfWeekType.Sunday, Soenneker.Enums.DayOfWeek.DayOfWeekType.Monday,
                     Soenneker.Enums.DayOfWeek.DayOfWeekType.Tuesday, Soenneker.Enums.DayOfWeek.DayOfWeekType.Wednesday,
                     Soenneker.Enums.DayOfWeek.DayOfWeekType.Thursday, Soenneker.Enums.DayOfWeek.DayOfWeekType.Friday,
                     Soenneker.Enums.DayOfWeek.DayOfWeekType.Saturday })
        {
            if (day.ToChar() != day.ToLetter()[0])
                throw new System.InvalidOperationException();
        }

        if (DayOfWeekExtension.ToChar(null) != '\0')
            throw new System.InvalidOperationException();
    }
}
