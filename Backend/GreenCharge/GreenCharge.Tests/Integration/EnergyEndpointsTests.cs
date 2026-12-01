using System.Net;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Errors;
using GreenCharge.Tests.Common;
using static GreenCharge.Tests.Common.GenerationIntervals;
using static GreenCharge.Tests.Common.TestData;

namespace GreenCharge.Tests.Integration;

// Now is 2026-12-01 08:00 UTC. In December UK time equals UTC.
public class EnergyEndpointsTests(GreenChargeApiFactory factory) : ApiTest(factory)
{
    [Fact]
    public async Task GetMix_ReturnsTodayTomorrowAndDayAfter()
    {
        CarbonIntensity.NextResult = SameSlots(Utc("2026-12-01 00:00"), 48, ("wind", 70), ("gas", 30));

        var response = await Get("/api/energy/mix");

        CarbonIntensity.RequestedPeriod.Should().Be(new ForecastPeriodDto(Utc("2026-12-01 00:00"), Utc("2026-12-04 00:00")));

        var days = await ReadData<List<DailyEnergyMixDto>>(response);
        days.Select(d => d.Date.ToString("yyyy-MM-dd")).Should().Equal("2026-12-01", "2026-12-02", "2026-12-03");
        days[0].CleanEnergyPercentage.Should().Be(70);
        days[0].IsComplete.Should().BeTrue();
        days[1].CleanEnergyPercentage.Should().BeNull(); // no forecast for this day yet
    }

    [Fact]
    public async Task GetBestWindow_SearchesTomorrowAndDayAfter()
    {
        CarbonIntensity.NextResult = CleanSlots(Utc("2026-12-02 04:00"), 20, 20, 90, 90, 20, 20);

        var response = await Get("/api/energy/best-window?hours=1");

        CarbonIntensity.RequestedPeriod.Should().Be(new ForecastPeriodDto(Utc("2026-12-02 00:00"), Utc("2026-12-04 00:00")));

        var window = await ReadData<BestChargingWindowDto>(response);
        window.Should().Be(new BestChargingWindowDto(Utc("2026-12-02 05:00"), Utc("2026-12-02 06:00"), 90));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task GetBestWindow_NotOneToSixHours_Returns400(int hours)
    {
        var response = await Get($"/api/energy/best-window?hours={hours}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ReadErrorCodes(response)).Should().Equal("Hours");
    }

    [Fact]
    public async Task GetMix_ExternalApiDown_Returns503()
    {
        CarbonIntensity.NextResult = EnergyErrors.ExternalApiUnavailable();

        var response = await Get("/api/energy/mix");

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }
}
