using System.Text.Json;
using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Errors;
using GreenCharge.Core.Energy;
using GreenCharge.Infrastructure.CarbonIntensity.Specifications;
using Microsoft.Extensions.Logging;

namespace GreenCharge.Infrastructure.CarbonIntensity;

// Client for https://carbon-intensity.github.io/api-definitions/#get-generation-from-to
public class CarbonIntensityClient(HttpClient httpClient, ILogger<CarbonIntensityClient> logger) : ICarbonIntensityClient
{
    public async Task<Result<List<GenerationInterval>>> GetGenerationAsync(
        ForecastPeriodDto period, CancellationToken cancellationToken = default)
    {
        var url = $"generation/{FormatDate(period.From)}/{FormatDate(period.To)}";

        try
        {
            var response = await httpClient.GetFromJsonAsync<GenerationResponse>(url, cancellationToken);
            if (response?.Data is null)
            {
                logger.LogWarning("Carbon Intensity API request {Url} returned no data", url);
                return EnergyErrors.ExternalApiUnavailable();
            }

            var intervals = response.Data.ConvertAll(ToGenerationInterval);

            return new GenerationIntervalsInPeriodSpec(period).Evaluate(intervals).ToList();
        }
        catch (HttpRequestException exception)
        {
            return ApiUnavailable(exception, url);
        }
        catch (JsonException exception)
        {
            return ApiUnavailable(exception, url);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient reports a timeout as TaskCanceledException.
            // If the caller cancelled the request, the exception is not caught.
            return ApiUnavailable(exception, url);
        }
    }

    private Error ApiUnavailable(Exception exception, string url)
    {
        logger.LogWarning(exception, "Carbon Intensity API request {Url} failed", url);
        return EnergyErrors.ExternalApiUnavailable();
    }

    private static string FormatDate(DateTimeOffset date) => date.UtcDateTime.ToString("yyyy-MM-ddTHH:mmZ");

    private static GenerationInterval ToGenerationInterval(GenerationData data)
    {
        var mix = data.GenerationMix.ToDictionary(share => share.Fuel, share => share.Percentage);

        return new GenerationInterval(data.From, data.To, mix);
    }
}
