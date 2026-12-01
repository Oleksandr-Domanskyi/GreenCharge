using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Errors;
using GreenCharge.Application.Mappers;
using GreenCharge.Application.Services;
using MediatR;

namespace GreenCharge.Application.Features.Reservations.Commands.CreateReservation;

public class CreateReservationCommandHandler(
    IReservationRepository reservationRepository,
    IChargerRepository chargerRepository,
    DailyBookingLimitService dailyLimit,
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

        var userSlots = await reservationRepository.GetUserSlotsAsync(command.UserId, dailyLimit.DaysOf(slot), cancellationToken);
        var dayOverLimit = dailyLimit.FindDayOverLimit(userSlots, slot);
        if (dayOverLimit is not null)
        {
            return ReservationErrors.DailyLimitReached(dayOverLimit.Value, DailyBookingLimitService.MaxHoursPerDay);
        }

        var reservation = ReservationMapper.ToEntity(slot, command.UserId, timeProvider.GetUtcNow());
        var isAdded = await reservationRepository.TryAddAsync(reservation, cancellationToken);
        if (!isAdded)
        {
            return ReservationErrors.SlotTaken(charger.Name);
        }

        return ReservationMapper.ToDto(reservation, charger);
    }
}
