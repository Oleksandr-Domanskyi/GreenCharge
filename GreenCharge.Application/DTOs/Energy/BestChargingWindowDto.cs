namespace GreenCharge.Application.DTOs.Energy;

public record BestChargingWindowDto(DateTimeOffset StartsAt, DateTimeOffset EndsAt, double CleanEnergyPercentage);
