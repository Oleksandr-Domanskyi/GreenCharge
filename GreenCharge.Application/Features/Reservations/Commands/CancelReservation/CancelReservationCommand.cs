using GreenCharge.Application.Common;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Commands.CancelReservation;

public record CancelReservationCommand(Guid ReservationId, string UserId) : IRequest<Result>;
