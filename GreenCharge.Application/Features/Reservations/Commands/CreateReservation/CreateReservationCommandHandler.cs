using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Errors;
using GreenCharge.Application.Mappers;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Commands.CreateReservation;

public class CreateReservationCommandHandler(
    IReservationRepository reservationRepository,
    IChargerRepository chargerRepository,
    TimeProvider timeProvider)
    : IRequestHandler<CreateReservationCommand, Result<ReservationDto>>
{
    public async Task<Result<ReservationDto>> Handle(CreateReservationCommand command, CancellationToken cancellationToken)
    {
        var charger = await chargerRepository.GetByIdAsync(command.ChargerId, cancellationToken);
        if (charger is null)
        {
            return ReservationErrors.ChargerNotFound(command.ChargerId);
        }

        var startsAt = command.StartsAt.ToUniversalTime();
        var slot = new ChargerTimeSlotDto(charger.Id, startsAt, startsAt.AddHours(command.DurationHours));

        var isSlotTaken = await reservationRepository.HasOverlapAsync(slot, cancellationToken);
        if (isSlotTaken)
        {
            return ReservationErrors.SlotTaken(charger.Name);
        }

        var reservation = ReservationMapper.ToEntity(slot, command.UserId, timeProvider.GetUtcNow());
        await reservationRepository.AddAsync(reservation, cancellationToken);

        return ReservationMapper.ToDto(reservation, charger);
    }
}
