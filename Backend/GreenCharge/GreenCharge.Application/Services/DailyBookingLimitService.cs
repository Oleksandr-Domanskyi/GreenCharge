using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Energy;

namespace GreenCharge.Application.Services;

// One user can book at most 6 hours per day (UK time) across all chargers, so nobody can take all the time.
// A booking that crosses midnight counts towards both days.
public class DailyBookingLimitService
{
    public const int MaxHoursPerDay = 6;

    // The UK days the slot touches: the user's bookings in this period are needed for the check.
    public ReservationPeriodFilterDto DaysOf(ChargerTimeSlotDto slot)
    {
        var (firstDay, lastDay) = FirstAndLastDay(slot);
        return new ReservationPeriodFilterDto(UkTime.StartOfDay(firstDay), UkTime.StartOfDay(lastDay.AddDays(1)));
    }

    // Returns the first day on which the user would have more than 6 booked hours, or null if the new slot fits.
    public DateOnly? FindDayOverLimit(IReadOnlyList<ChargerTimeSlotDto> userSlots, ChargerTimeSlotDto newSlot)
    {
        var (firstDay, lastDay) = FirstAndLastDay(newSlot);
        for (var day = firstDay; day <= lastDay; day = day.AddDays(1))
        {
            var dayStart = UkTime.StartOfDay(day);
            var dayEnd = UkTime.StartOfDay(day.AddDays(1));

            var bookedHours = userSlots.Append(newSlot).Sum(slot => HoursWithin(slot, dayStart, dayEnd));
            if (bookedHours > MaxHoursPerDay)
            {
                return day;
            }
        }

        return null;
    }

    private static (DateOnly First, DateOnly Last) FirstAndLastDay(ChargerTimeSlotDto slot) =>
        (UkTime.DateOf(slot.StartsAt), UkTime.DateOf(slot.EndsAt.AddTicks(-1)));

    private static double HoursWithin(ChargerTimeSlotDto slot, DateTimeOffset from, DateTimeOffset to)
    {
        var start = slot.StartsAt > from ? slot.StartsAt : from;
        var end = slot.EndsAt < to ? slot.EndsAt : to;
        return end > start ? (end - start).TotalHours : 0;
    }
}
