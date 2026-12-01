using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Application.Mappers;
using GreenCharge.Core.Entities;
using GreenCharge.Infrastructure.Database.Specifications;

namespace GreenCharge.Tests.Common;

// Uses the same Ardalis specifications as the real repository, evaluated in memory instead of SQL.
public class InMemoryChargerRepository(InMemoryDatabase database) : IChargerRepository
{
    private static readonly Func<Charger, ChargerDto> ToDto = ChargerMapper.Projection.Compile();

    public Task<List<ChargerDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChargersByNameSpec().Evaluate(database.Chargers).Select(ToDto).ToList());

    public Task<ChargerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChargerByIdSpec(id).Evaluate(database.Chargers).Select(ToDto).FirstOrDefault());
}
