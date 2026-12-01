using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Core.Entities;

namespace GreenCharge.Application.Contracts;

public interface IReservationRepository
{
    Task<List<ReservationDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ReservationDto>> GetInPeriodAsync(ReservationPeriodFilterDto filter, CancellationToken cancellationToken = default);
    Task<List<ChargerTimeSlotDto>> GetUserSlotsAsync(string userId, ReservationPeriodFilterDto period, CancellationToken cancellationToken = default);
    Task<bool> HasOverlapAsync(ChargerTimeSlotDto slot, CancellationToken cancellationToken = default);
    // Returns false when another reservation took the slot after HasOverlapAsync was checked.
    Task<bool> TryAddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task<bool> DeleteForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}
