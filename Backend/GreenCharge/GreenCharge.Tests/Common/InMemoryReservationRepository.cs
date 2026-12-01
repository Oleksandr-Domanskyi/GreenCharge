using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Mappers;
using GreenCharge.Core.Entities;
using GreenCharge.Infrastructure.Database.Specifications;

namespace GreenCharge.Tests.Common;

// Uses the same Ardalis specifications as the real repository, evaluated in memory instead of SQL.
public class InMemoryReservationRepository(InMemoryDatabase database) : IReservationRepository
{
    private static readonly Func<Reservation, ReservationDto> ToDto = ReservationMapper.Projection.Compile();
    private static readonly Func<Reservation, ChargerTimeSlotDto> ToSlot = ReservationMapper.SlotProjection.Compile();

    public Task<List<ReservationDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ReservationsByUserSpec(userId).Evaluate(database.Reservations).Select(ToDto).ToList());

    public Task<List<ReservationDto>> GetInPeriodAsync(ReservationPeriodFilterDto filter, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ReservationsInPeriodSpec(filter).Evaluate(database.Reservations).Select(ToDto).ToList());

    public Task<List<ChargerTimeSlotDto>> GetUserSlotsAsync(string userId, ReservationPeriodFilterDto period, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ReservationsByUserInPeriodSpec(userId, period).Evaluate(database.Reservations).Select(ToSlot).ToList());

    public Task<bool> HasOverlapAsync(ChargerTimeSlotDto slot, CancellationToken cancellationToken = default) =>
        Task.FromResult(new OverlappingReservationsSpec(slot).Evaluate(database.Reservations).Any());

    // Behaves like the database exclusion constraint: checking and adding happen as one step.
    public Task<bool> TryAddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        lock (database)
        {
            var slot = new ChargerTimeSlotDto(reservation.ChargerId, reservation.StartsAt, reservation.EndsAt);
            if (new OverlappingReservationsSpec(slot).Evaluate(database.Reservations).Any())
            {
                return Task.FromResult(false);
            }

            reservation.Charger = database.Chargers.Single(c => c.Id == reservation.ChargerId);
            database.Reservations.Add(reservation);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var reservation = new ReservationByIdAndUserSpec(id, userId).Evaluate(database.Reservations).FirstOrDefault();
        if (reservation is null)
        {
            return Task.FromResult(false);
        }

        database.Reservations.Remove(reservation);
        return Task.FromResult(true);
    }
}
