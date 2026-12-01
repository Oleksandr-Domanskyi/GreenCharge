using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Tests.Common;

namespace GreenCharge.Tests.Integration;

public class ChargerEndpointsTests(GreenChargeApiFactory factory) : ApiTest(factory)
{
    [Fact]
    public async Task GetAll_ReturnsThreeChargersSortedByName()
    {
        var response = await Get("/api/chargers");

        var chargers = await ReadData<List<ChargerDto>>(response);
        chargers.Select(c => c.Name).Should().Equal("King's Cross", "Piccadilly", "Waverley");
    }
}
