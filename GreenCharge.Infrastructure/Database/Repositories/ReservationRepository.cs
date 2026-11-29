using Ardalis.Specification.EntityFrameworkCore;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Mappers;
using GreenCharge.Core.Entities;
using GreenCharge.Infrastructure.Database.Specifications;
using Microsoft.EntityFrameworkCore;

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

    public Task<bool> HasOverlapAsync(ChargerTimeSlotDto slot, CancellationToken cancellationToken = default) =>
        dbContext.Reservations
            .WithSpecification(new OverlappingReservationsSpec(slot))
            .AnyAsync(cancellationToken);

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        dbContext.Reservations.Add(reservation);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var deleted = await dbContext.Reservations
            .WithSpecification(new ReservationByIdAndUserSpec(id, userId))
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }
}
