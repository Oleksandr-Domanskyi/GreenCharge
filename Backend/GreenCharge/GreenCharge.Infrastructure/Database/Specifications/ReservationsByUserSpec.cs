using Ardalis.Specification;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ReservationsByUserSpec : Specification<Reservation>
{
    public ReservationsByUserSpec(string userId)
    {
        Query.Where(r => r.UserId == userId)
            .OrderBy(r => r.StartsAt);
    }
}
