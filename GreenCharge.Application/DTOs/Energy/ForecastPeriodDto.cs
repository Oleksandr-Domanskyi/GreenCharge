namespace GreenCharge.Application.DTOs.Energy;

// Half-open period [From, To) in UTC.
public record ForecastPeriodDto(DateTimeOffset From, DateTimeOffset To);
