using System.Globalization;
using GreenCharge.Application.Common;

namespace GreenCharge.Application.Errors;

public static class ReservationErrors
{
    public static Error ChargerNotFound(Guid chargerId) =>
        Error.NotFound("Charger.NotFound", $"Charger '{chargerId}' was not found.");

    public static Error SlotTaken(string chargerName) =>
        Error.Conflict("Reservation.SlotTaken", $"Charger '{chargerName}' is already reserved at this time.");

    public static Error DailyLimitReached(DateOnly day, int maxHours) =>
        Error.Conflict(
            "Reservation.DailyLimit",
            $"You can book at most {maxHours} hours a day. This booking would go over the limit on {day.ToString("d MMMM", CultureInfo.InvariantCulture)}.");

    public static Error NotFound(Guid reservationId) =>
        Error.NotFound("Reservation.NotFound", $"Reservation '{reservationId}' was not found.");
}
