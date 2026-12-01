using System.Net.Http.Json;

namespace GreenCharge.Tests.Common;

// Base class for API tests: sends requests to the real API running on in-memory data.
public abstract class ApiTest : IClassFixture<GreenChargeApiFactory>
{
    private readonly HttpClient _client;

    protected ApiTest(GreenChargeApiFactory factory)
    {
        factory.Database.Reset();

        Database = factory.Database;
        CarbonIntensity = factory.CarbonIntensity;
        _client = factory.CreateClient();
    }

    protected InMemoryDatabase Database { get; }
    protected FakeCarbonIntensityClient CarbonIntensity { get; }

    protected Task<HttpResponseMessage> Get(string url, string? userId = null) => Send(HttpMethod.Get, url, userId);

    protected Task<HttpResponseMessage> Post(string url, object body, string userId) => Send(HttpMethod.Post, url, userId, body);

    protected Task<HttpResponseMessage> Delete(string url, string userId) => Send(HttpMethod.Delete, url, userId);

    protected Task<HttpResponseMessage> Send(HttpRequestMessage request) =>
        _client.SendAsync(request, TestContext.Current.CancellationToken);

    protected static async Task<T> ReadData<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(TestContext.Current.CancellationToken);
        return body!.Data!;
    }

    protected static async Task<List<string>> ReadErrorCodes(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<object>>(TestContext.Current.CancellationToken);
        return body!.Errors.Select(error => error.Code).ToList();
    }

    private Task<HttpResponseMessage> Send(HttpMethod method, string url, string? userId, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);

        if (userId is not null)
        {
            request.Headers.Add("X-User-Id", userId);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return Send(request);
    }
}
