using GreenCharge.Tests.Common;

namespace GreenCharge.Tests.Integration;

public class CorsTests(GreenChargeApiFactory factory) : ApiTest(factory)
{
    [Fact]
    public async Task FrontendCanSendRequestsWithUserIdHeader()
    {
        // The browser asks this before a cross-site POST with a custom header.
        var preflight = new HttpRequestMessage(HttpMethod.Options, "/api/reservations");
        preflight.Headers.Add("Origin", "http://localhost:5173");
        preflight.Headers.Add("Access-Control-Request-Method", "POST");
        preflight.Headers.Add("Access-Control-Request-Headers", "x-user-id");

        var response = await Send(preflight);

        response.Headers.GetValues("Access-Control-Allow-Origin").Should().Equal("http://localhost:5173");
        response.Headers.GetValues("Access-Control-Allow-Headers").Should().Equal("x-user-id");
    }
}
