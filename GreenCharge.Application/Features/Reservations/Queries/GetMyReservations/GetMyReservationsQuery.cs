using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Reservations;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Queries.GetMyReservations;

public record GetMyReservationsQuery(string UserId) : IRequest<Result<List<ReservationDto>>>;
