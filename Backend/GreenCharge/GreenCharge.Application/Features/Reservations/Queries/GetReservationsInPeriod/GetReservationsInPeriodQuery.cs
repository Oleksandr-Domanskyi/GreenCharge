using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Reservations;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Queries.GetReservationsInPeriod;

public record GetReservationsInPeriodQuery(DateTimeOffset From, DateTimeOffset To, Guid? ChargerId = null)
    : IRequest<Result<List<ReservationDto>>>;
