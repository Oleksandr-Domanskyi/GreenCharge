using Ardalis.Specification;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ReservationsInPeriodSpec : Specification<Reservation>
{
    public ReservationsInPeriodSpec(ReservationPeriodFilterDto filter)
    {
        Query.Where(r => r.StartsAt < filter.To && filter.From < r.EndsAt)
            .Where(r => r.ChargerId == filter.ChargerId, filter.ChargerId.HasValue)
            .OrderBy(r => r.StartsAt);
    }
}
