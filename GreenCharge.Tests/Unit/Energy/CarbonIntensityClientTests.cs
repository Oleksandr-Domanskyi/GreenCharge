using System.Net;
using System.Text.Json;
using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Infrastructure.CarbonIntensity;
using Microsoft.Extensions.Logging.Abstractions;
using static GreenCharge.Tests.Common.TestData;

namespace GreenCharge.Tests.Unit.Energy;

public class CarbonIntensityClientTests
{
    private static readonly ForecastPeriodDto Period = new(Utc("2026-12-01 00:00"), Utc("2026-12-04 00:00"));

    [Fact]
    public async Task RequestsThePeriod_AndDropsTheSlotBeforeIt()
    {
        // The API also returns the 23:30 slot that ends at the start of the period.
        var api = new FakeApi(HttpStatusCode.OK, GenerationJson(
            ApiSlot("2026-11-30 23:30", ("gas", 100)),
            ApiSlot("2026-12-01 00:00", ("wind", 50.8), ("gas", 49.2))));

        var result = await CreateClient(api).GetGenerationAsync(Period, TestContext.Current.CancellationToken);

        api.RequestedUrl.Should().Be("https://api.test/generation/2026-12-01T00:00Z/2026-12-04T00:00Z");

        var slot = result.Data.Should().ContainSingle().Subject;
        slot.From.Should().Be(Utc("2026-12-01 00:00"));
        slot.Mix.Should().BeEquivalentTo(new Dictionary<string, double> { ["wind"] = 50.8, ["gas"] = 49.2 });
    }

    [Fact]
    public async Task ServerError_ReturnsUnavailable()
    {
        var api = new FakeApi(HttpStatusCode.InternalServerError, "");

        var result = await CreateClient(api).GetGenerationAsync(Period, TestContext.Current.CancellationToken);

        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Unavailable);
    }

    [Fact]
    public async Task ResponseWithoutData_ReturnsUnavailable()
    {
        var api = new FakeApi(HttpStatusCode.OK, "{}");

        var result = await CreateClient(api).GetGenerationAsync(Period, TestContext.Current.CancellationToken);

        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Unavailable);
    }

    // Builds JSON in the shape of GET /generation/{from}/{to}.
    private static string GenerationJson(params object[] slots) => JsonSerializer.Serialize(new { data = slots });

    private static object ApiSlot(string from, params (string Fuel, double Percentage)[] mix) => new
    {
        from = Utc(from),
        to = Utc(from).AddMinutes(30),
        generationmix = mix.Select(source => new { fuel = source.Fuel, perc = source.Percentage }),
    };

    private static CarbonIntensityClient CreateClient(FakeApi api) =>
        new(new HttpClient(api) { BaseAddress = new Uri("https://api.test/") }, NullLogger<CarbonIntensityClient>.Instance);

    // Answers every request with the same response and remembers the requested URL.
    private class FakeApi(HttpStatusCode statusCode, string json) : HttpMessageHandler
    {
        public string? RequestedUrl { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestedUrl = request.RequestUri!.ToString();
            return Task.FromResult(new HttpResponseMessage(statusCode) { Content = new StringContent(json) });
        }
    }
}
