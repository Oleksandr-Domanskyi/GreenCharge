using Ardalis.Specification;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ReservationByIdAndUserSpec : SingleResultSpecification<Reservation>
{
    public ReservationByIdAndUserSpec(Guid reservationId, string userId)
    {
        Query.Where(r => r.Id == reservationId && r.UserId == userId);
    }
}
