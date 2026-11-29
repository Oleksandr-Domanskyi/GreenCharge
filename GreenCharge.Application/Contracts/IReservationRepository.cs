using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Application.Contracts;

public interface IReservationRepository
{
    Task<List<ReservationDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ReservationDto>> GetInPeriodAsync(ReservationPeriodFilterDto filter, CancellationToken cancellationToken = default);
    Task<bool> HasOverlapAsync(ChargerTimeSlotDto slot, CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task<bool> DeleteForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}
