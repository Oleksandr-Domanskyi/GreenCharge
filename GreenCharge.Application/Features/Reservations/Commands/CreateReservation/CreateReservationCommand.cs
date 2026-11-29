using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Reservations;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Commands.CreateReservation;

public record CreateReservationCommand(string UserId, Guid ChargerId, DateTimeOffset StartsAt, int DurationHours)
    : IRequest<Result<ReservationDto>>;
