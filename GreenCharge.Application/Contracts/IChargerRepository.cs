using GreenCharge.Application.DTOs.Chargers;

namespace GreenCharge.Application.Contracts;

public interface IChargerRepository
{
    Task<List<ChargerDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ChargerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
