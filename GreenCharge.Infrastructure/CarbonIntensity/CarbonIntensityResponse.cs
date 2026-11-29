using System.Text.Json.Serialization;

namespace GreenCharge.Infrastructure.CarbonIntensity;

// JSON returned by GET /generation/{from}/{to}:

internal record GenerationResponse(List<GenerationData> Data);
internal record GenerationData(DateTimeOffset From, DateTimeOffset To, [property: JsonPropertyName("generationmix")] List<FuelShare> GenerationMix);
internal record FuelShare(string Fuel, [property: JsonPropertyName("perc")] double Percentage);
