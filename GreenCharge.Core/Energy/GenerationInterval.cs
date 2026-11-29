namespace GreenCharge.Core.Energy;

// One 30-minute slot of the UK generation mix. Mix maps a fuel name to its share in percent.
public record GenerationInterval(DateTimeOffset From, DateTimeOffset To, IReadOnlyDictionary<string, double> Mix);
