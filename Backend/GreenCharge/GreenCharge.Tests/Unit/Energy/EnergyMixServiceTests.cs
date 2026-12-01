using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Services;
using GreenCharge.Core.Energy;
using static GreenCharge.Tests.Common.GenerationIntervals;
using static GreenCharge.Tests.Common.TestData;

namespace GreenCharge.Tests.Unit.Energy;

// 2 December: the UK is on GMT, so the day starts at 00:00 UTC.
public class EnergyMixServiceTests
{
    private static readonly DateOnly Day = new(2026, 12, 2);
    private static readonly DateTimeOffset Midnight = Utc("2026-12-02 00:00");

    private readonly EnergyMixService _service = new();

    [Fact]
    public void AveragesEverySource()
    {
        var day = MixOf(
            Slot(Midnight, ("wind", 60), ("gas", 40)),
            Slot(Midnight.AddMinutes(30), ("wind", 20), ("gas", 50), ("solar", 30)));

        day.Sources.Should().Equal(new EnergySourceDto("gas", 45), new EnergySourceDto("wind", 40), new EnergySourceDto("solar", 15));
        day.CleanEnergyPercentage.Should().Be(55); // wind 40 + solar 15
    }

    [Fact]
    public void CleanEnergyIsBiomassNuclearHydroWindAndSolar()
    {
        var day = MixOf(Slot(Midnight,
            ("biomass", 10), ("nuclear", 20), ("hydro", 5), ("wind", 30), ("solar", 5),
            ("gas", 20), ("coal", 5), ("imports", 3), ("other", 2)));

        day.CleanEnergyPercentage.Should().Be(70);
    }

    [Fact]
    public void DayWithMissingSlots_IsIncomplete()
    {
        var day = MixOf(SameSlots(Midnight, 31, ("wind", 80), ("gas", 20)));

        day.IntervalCount.Should().Be(31);
        day.ExpectedIntervalCount.Should().Be(48);
        day.IsComplete.Should().BeFalse();
        day.CleanEnergyPercentage.Should().Be(80);
    }

    [Fact]
    public void DayWithoutData_HasNoPercentages()
    {
        var day = MixOf();

        day.CleanEnergyPercentage.Should().BeNull();
        day.Sources.Should().BeEmpty();
        day.IsComplete.Should().BeFalse();
    }

    [Theory]
    [InlineData("2027-03-28", 46)] // clocks go forward: 23-hour day
    [InlineData("2027-10-31", 50)] // clocks go back: 25-hour day
    public void DaysWhenClocksChange_HaveDifferentSlotCount(string date, int expectedSlots)
    {
        var day = _service.GetDailyMix([], DateOnly.Parse(date), dayCount: 1).Single();

        day.ExpectedIntervalCount.Should().Be(expectedSlots);
    }

    private DailyEnergyMixDto MixOf(params IReadOnlyList<GenerationInterval> slots) =>
        _service.GetDailyMix(slots, Day, dayCount: 1).Single();
}
