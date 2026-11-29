namespace GreenCharge.Application.DTOs.Reservations;

public record ReservationDto(
    Guid Id,
    Guid ChargerId,
    string ChargerName,
    string ChargerLocation,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);
