using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Services;
using static GreenCharge.Tests.Common.GenerationIntervals;
using static GreenCharge.Tests.Common.TestData;

namespace GreenCharge.Tests.Unit.Energy;

// The numbers passed to CleanSlots are the clean energy share of consecutive 30-minute slots.
public class ChargingWindowServiceTests
{
    private static readonly ForecastPeriodDto TwoDays = new(Utc("2026-12-02 00:00"), Utc("2026-12-04 00:00"));

    private readonly ChargingWindowService _service = new();

    [Fact]
    public void PicksWindowWithHighestAverage()
    {
        var slots = CleanSlots(Utc("2026-12-02 00:00"), 10, 20, 90, 80, 30);

        var window = _service.FindCleanestWindow(slots, TwoDays, hours: 1);

        window.Should().Be(new BestChargingWindowDto(Utc("2026-12-02 01:00"), Utc("2026-12-02 02:00"), 85));
    }

    [Fact]
    public void WindowCanCrossMidnight()
    {
        var slots = CleanSlots(Utc("2026-12-02 22:00"), 10, 10, 95, 95, 95, 95, 10, 10);

        var window = _service.FindCleanestWindow(slots, TwoDays, hours: 2);

        window.Should().Be(new BestChargingWindowDto(Utc("2026-12-02 23:00"), Utc("2026-12-03 01:00"), 95));
    }

    [Fact]
    public void SkipsWindowWithMissingSlot()
    {
        // 00:00-01:00 has a gap, so the complete 01:00-02:00 window wins even though it is less clean.
        var slots = CleanSlots(Utc("2026-12-02 00:00"), 100, null, 40, 40);

        var window = _service.FindCleanestWindow(slots, TwoDays, hours: 1);

        window.Should().Be(new BestChargingWindowDto(Utc("2026-12-02 01:00"), Utc("2026-12-02 02:00"), 40));
    }

    [Fact]
    public void ReturnsNull_WhenThereIsNotEnoughData()
    {
        var slots = CleanSlots(Utc("2026-12-02 00:00"), 50, 50, 50); // only 1.5 hours

        var window = _service.FindCleanestWindow(slots, TwoDays, hours: 2);

        window.Should().BeNull();
    }
}
