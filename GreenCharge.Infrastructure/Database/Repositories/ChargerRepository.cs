using Ardalis.Specification.EntityFrameworkCore;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Application.Mappers;
using GreenCharge.Infrastructure.Database.Specifications;
using Microsoft.EntityFrameworkCore;

namespace GreenCharge.Infrastructure.Database.Repositories;

public class ChargerRepository(GreenChargeDbContext dbContext) : IChargerRepository
{
    public Task<List<ChargerDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        dbContext.Chargers
            .WithSpecification(new ChargersByNameSpec())
            .Select(ChargerMapper.Projection)
            .ToListAsync(cancellationToken);

    public Task<ChargerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Chargers
            .WithSpecification(new ChargerByIdSpec(id))
            .Select(ChargerMapper.Projection)
            .FirstOrDefaultAsync(cancellationToken);
}
