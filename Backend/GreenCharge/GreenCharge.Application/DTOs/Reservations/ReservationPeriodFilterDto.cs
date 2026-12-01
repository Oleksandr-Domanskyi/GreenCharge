namespace GreenCharge.Application.DTOs.Reservations;

public record ReservationPeriodFilterDto(DateTimeOffset From, DateTimeOffset To, Guid? ChargerId = null);
