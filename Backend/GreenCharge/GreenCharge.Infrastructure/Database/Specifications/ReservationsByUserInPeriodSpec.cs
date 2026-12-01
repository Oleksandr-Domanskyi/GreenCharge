using Ardalis.Specification;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ReservationsByUserInPeriodSpec : Specification<Reservation>
{
    public ReservationsByUserInPeriodSpec(string userId, ReservationPeriodFilterDto period)
    {
        Query.Where(r => r.UserId == userId)
            .Where(r => r.StartsAt < period.To && period.From < r.EndsAt);
    }
}
