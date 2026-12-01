using Ardalis.Specification.EntityFrameworkCore;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Mappers;
using GreenCharge.Core.Entities;
using GreenCharge.Infrastructure.Database.Specifications;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GreenCharge.Infrastructure.Database.Repositories;

public class ReservationRepository(GreenChargeDbContext dbContext) : IReservationRepository
{
    public Task<List<ReservationDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default) =>
        dbContext.Reservations
            .WithSpecification(new ReservationsByUserSpec(userId))
            .Select(ReservationMapper.Projection)
            .ToListAsync(cancellationToken);

    public Task<List<ReservationDto>> GetInPeriodAsync(ReservationPeriodFilterDto filter, CancellationToken cancellationToken = default) =>
        dbContext.Reservations
            .WithSpecification(new ReservationsInPeriodSpec(filter))
            .Select(ReservationMapper.Projection)
            .ToListAsync(cancellationToken);

    public Task<List<ChargerTimeSlotDto>> GetUserSlotsAsync(string userId, ReservationPeriodFilterDto period, CancellationToken cancellationToken = default) =>
        dbContext.Reservations
            .WithSpecification(new ReservationsByUserInPeriodSpec(userId, period))
            .Select(ReservationMapper.SlotProjection)
            .ToListAsync(cancellationToken);

    public Task<bool> HasOverlapAsync(ChargerTimeSlotDto slot, CancellationToken cancellationToken = default) =>
        dbContext.Reservations
            .WithSpecification(new OverlappingReservationsSpec(slot))
            .AnyAsync(cancellationToken);

    // Two requests for the same slot can both pass HasOverlapAsync. The database exclusion constraint
    // (see the AddReservationOverlapConstraint migration) then rejects the second one.
    public async Task<bool> TryAddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        dbContext.Reservations.Add(reservation);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation })
        {
            dbContext.Entry(reservation).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> DeleteForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var deleted = await dbContext.Reservations
            .WithSpecification(new ReservationByIdAndUserSpec(id, userId))
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }
}
