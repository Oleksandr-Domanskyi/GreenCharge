using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Queries.GetReservationsInPeriod;

public class GetReservationsInPeriodQueryHandler(IReservationRepository reservationRepository) : IRequestHandler<GetReservationsInPeriodQuery, Result<List<ReservationDto>>>
{
    public async Task<Result<List<ReservationDto>>> Handle(GetReservationsInPeriodQuery query, CancellationToken cancellationToken)
    {
        var filter = new ReservationPeriodFilterDto(query.From.ToUniversalTime(), query.To.ToUniversalTime(), query.ChargerId);

        return await reservationRepository.GetInPeriodAsync(filter, cancellationToken);
    }
}
