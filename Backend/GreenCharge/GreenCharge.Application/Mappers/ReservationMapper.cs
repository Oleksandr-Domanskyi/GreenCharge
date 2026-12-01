using System.Linq.Expressions;
using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Application.Mappers;

public static class ReservationMapper
{
    // An expression, so EF Core turns it into SQL inside Select.
    public static Expression<Func<Reservation, ReservationDto>> Projection { get; } = reservation => new ReservationDto(
        reservation.Id,
        reservation.ChargerId,
        reservation.Charger.Name,
        reservation.Charger.Location,
        reservation.StartsAt,
        reservation.EndsAt);

    public static Expression<Func<Reservation, ChargerTimeSlotDto>> SlotProjection { get; } = reservation =>
        new ChargerTimeSlotDto(reservation.ChargerId, reservation.StartsAt, reservation.EndsAt);

    public static Reservation ToEntity(ChargerTimeSlotDto slot, string userId, DateTimeOffset createdAt) => new()
    {
        Id = Guid.NewGuid(),
        ChargerId = slot.ChargerId,
        UserId = userId,
        StartsAt = slot.StartsAt,
        EndsAt = slot.EndsAt,
        CreatedAt = createdAt,
    };

    public static ReservationDto ToDto(Reservation reservation, ChargerDto charger) => new(
        reservation.Id,
        charger.Id,
        charger.Name,
        charger.Location,
        reservation.StartsAt,
        reservation.EndsAt);
}
