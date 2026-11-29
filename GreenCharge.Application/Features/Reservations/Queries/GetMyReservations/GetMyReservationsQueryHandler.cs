using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Queries.GetMyReservations;

public class GetMyReservationsQueryHandler(IReservationRepository reservationRepository)
    : IRequestHandler<GetMyReservationsQuery, Result<List<ReservationDto>>>
{
    public async Task<Result<List<ReservationDto>>> Handle(GetMyReservationsQuery query, CancellationToken cancellationToken)
    {
        return await reservationRepository.GetByUserAsync(query.UserId, cancellationToken);
    }
}
