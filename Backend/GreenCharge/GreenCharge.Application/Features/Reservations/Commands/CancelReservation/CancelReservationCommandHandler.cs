using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.Errors;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Commands.CancelReservation;

public class CancelReservationCommandHandler(IReservationRepository reservationRepository)
    : IRequestHandler<CancelReservationCommand, Result>
{
    public async Task<Result> Handle(CancelReservationCommand command, CancellationToken cancellationToken)
    {
        var isDeleted = await reservationRepository.DeleteForUserAsync(command.ReservationId, command.UserId, cancellationToken);
        if (!isDeleted)
        {
            return ReservationErrors.NotFound(command.ReservationId);
        }

        return Result.Ok();
    }
}
