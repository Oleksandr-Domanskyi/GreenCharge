namespace GreenCharge.Application.DTOs.Reservations;

public record ChargerTimeSlotDto(Guid ChargerId, DateTimeOffset StartsAt, DateTimeOffset EndsAt);
