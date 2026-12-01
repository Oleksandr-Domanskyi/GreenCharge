namespace GreenCharge.Application.DTOs.Reservations;

public record CreateReservationDto(Guid ChargerId, DateTimeOffset StartsAt, int DurationHours);
