using Ardalis.Specification;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class OverlappingReservationsSpec : Specification<Reservation>
{
    public OverlappingReservationsSpec(ChargerTimeSlotDto slot)
    {
        // End is exclusive, so a reservation ending at 10:00 does not overlap one starting at 10:00.
        Query.Where(r => r.ChargerId == slot.ChargerId && r.StartsAt < slot.EndsAt && slot.StartsAt < r.EndsAt);
    }
}
